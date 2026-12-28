using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace IcfHub.Api;

public static class MetricWorkbook
{
    private static readonly XNamespace Sheet = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace Office = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly XNamespace Package = "http://schemas.openxmlformats.org/package/2006/relationships";

    public static string ReadCsv(byte[] bytes)
    {
        try
        {
            using var stream = new MemoryStream(bytes, writable: false);
            using var zip = new ZipArchive(stream, ZipArchiveMode.Read);
            if (zip.Entries.Count > 256 || zip.Entries.Sum(entry => entry.Length) > 8_388_608 ||
                zip.Entries.Select(entry => entry.FullName).Distinct(StringComparer.Ordinal).Count() != zip.Entries.Count)
                throw new InvalidDataException("A pasta de trabalho excede os limites de leitura.");

            XDocument Read(string path)
            {
                var entry = zip.GetEntry(path) ?? throw new InvalidDataException("Estrutura Excel inválida.");
                using var input = entry.Open();
                using var reader = XmlReader.Create(input, new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 8_388_608
                });
                return XDocument.Load(reader);
            }

            var sheet = Read("xl/workbook.xml").Descendants(Sheet + "sheet").FirstOrDefault()
                ?? throw new InvalidDataException("Nenhuma planilha encontrada.");
            var id = (string?)sheet.Attribute(Office + "id");
            var rel = Read("xl/_rels/workbook.xml.rels").Descendants(Package + "Relationship")
                .SingleOrDefault(item => (string?)item.Attribute("Id") == id);
            var target = (string?)rel?.Attribute("Target");
            if (id is null || target is null || (string?)rel?.Attribute("TargetMode") == "External" ||
                !((string?)rel?.Attribute("Type") ?? "").EndsWith("/worksheet", StringComparison.Ordinal))
                throw new InvalidDataException("Referência de planilha inválida.");
            var path = target.StartsWith('/') ? target.TrimStart('/') : "xl/" + target;
            if (!path.StartsWith("xl/worksheets/", StringComparison.Ordinal) || path.Contains("..") || path.Contains('\\'))
                throw new InvalidDataException("Caminho de planilha inválido.");

            var strings = zip.GetEntry("xl/sharedStrings.xml") is null ? [] : Read("xl/sharedStrings.xml")
                .Descendants(Sheet + "si").Select(TextOf).ToArray();
            var rows = Read(path).Descendants(Sheet + "sheetData").Elements(Sheet + "row");
            var csv = new StringBuilder();
            var expectedRow = 1;
            foreach (var row in rows)
            {
                if (expectedRow > 1001 || (string?)row.Attribute("r") != expectedRow.ToString(System.Globalization.CultureInfo.InvariantCulture))
                    throw new InvalidDataException("Use até 1.000 linhas de dados contíguas.");
                var fields = new string[8];
                Array.Fill(fields, "");
                var used = new HashSet<int>();
                foreach (var cell in row.Elements(Sheet + "c"))
                {
                    var reference = (string?)cell.Attribute("r") ?? "";
                    var col = 0;
                    var index = 0;
                    while (index < reference.Length && reference[index] >= 'A' && reference[index] <= 'Z')
                        col = checked(col * 26 + reference[index++] - 'A' + 1);
                    if (col < 1 || col > 8 || reference[index..] != expectedRow.ToString(System.Globalization.CultureInfo.InvariantCulture) || !used.Add(col))
                        throw new InvalidDataException("Referência de célula inválida ou coluna fora do modelo.");
                    if (cell.Element(Sheet + "f") is not null) throw new InvalidDataException("Substitua fórmulas por valores.");
                    var value = cell.Element(Sheet + "v")?.Value ?? "";
                    var type = (string?)cell.Attribute("t");
                    if (type == "s")
                    {
                        if (!int.TryParse(value, out var shared) || shared < 0 || shared >= strings.Length)
                            throw new InvalidDataException("Texto compartilhado inválido.");
                        value = strings[shared];
                    }
                    else if (type == "inlineStr") value = TextOf(cell);
                    else if (type is not (null or "n" or "str")) throw new InvalidDataException("Tipo de célula não suportado.");
                    if (value.Length > 160 || value.Contains('\n') || value.Contains('\r'))
                        throw new InvalidDataException("Célula excede o limite ou contém quebra de linha.");
                    fields[col - 1] = value;
                }
                csv.AppendJoin(',', fields.Select(value => "\"" + value.Replace("\"", "\"\"") + "\"")).Append('\n');
                expectedRow++;
            }
            return csv.ToString();
        }
        catch (Exception error) when (error is XmlException or IOException or InvalidOperationException or OverflowException)
        {
            throw new InvalidDataException("Não foi possível ler a pasta de trabalho Excel.", error);
        }
    }

    private static string TextOf(XElement element) => string.Concat(element.Descendants(Sheet + "t").Select(text => text.Value));
}

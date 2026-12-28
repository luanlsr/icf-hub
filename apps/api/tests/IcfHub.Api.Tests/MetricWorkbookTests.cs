using System.IO.Compression;
using System.Text;
using IcfHub.Api;

namespace IcfHub.Api.Tests;

public sealed class MetricWorkbookTests
{
    [Fact]
    public void Reads_first_sheet_with_inline_and_shared_strings()
    {
        var bytes = Workbook("<row r=\"1\"><c r=\"A1\" t=\"s\"><v>0</v></c><c r=\"B1\" t=\"inlineStr\"><is><t>dimension</t></is></c></row>");
        Assert.Equal("\"name\",\"dimension\",\"\",\"\",\"\",\"\",\"\",\"\"\n", MetricWorkbook.ReadCsv(bytes));
    }

    [Fact]
    public void Rejects_formulas_and_invalid_archives()
    {
        Assert.Throws<InvalidDataException>(() => MetricWorkbook.ReadCsv(Workbook("<row r=\"1\"><c r=\"A1\"><f>1+1</f><v>2</v></c></row>")));
        Assert.Throws<InvalidDataException>(() => MetricWorkbook.ReadCsv([1, 2, 3]));
    }

    internal static byte[] Workbook(string rows)
    {
        using var output = new MemoryStream();
        using (var archive = new ZipArchive(output, ZipArchiveMode.Create, true))
        {
            void Add(string path, string content)
            {
                using var writer = new StreamWriter(archive.CreateEntry(path).Open(), new UTF8Encoding(false));
                writer.Write(content);
            }
            Add("xl/workbook.xml", "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"Dados\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
            Add("xl/_rels/workbook.xml.rels", "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/></Relationships>");
            Add("xl/worksheets/sheet1.xml", $"<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData>{rows}</sheetData></worksheet>");
            Add("xl/sharedStrings.xml", "<sst xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><si><t>name</t></si></sst>");
        }
        return output.ToArray();
    }
}

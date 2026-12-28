using IcfHub.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;
using System.Text.Json;

namespace IcfHub.Api;

public sealed class MetricValidationException(string message) : Exception(message);
public sealed record ValidatedMetricRow(int Number, string Status, string? Data, string? Errors);

public sealed class MetricFileValidator(AppDbContext db)
{
    private static readonly string[] Headers = ["name", "dimension", "measureUnit", "unitId", "value", "periodStart", "periodEnd", "source"];
    private const int MaxRows = 1000;

    public async Task<IReadOnlyList<ValidatedMetricRow>> ValidateAsync(Guid tenantId, string content, CancellationToken cancellationToken)
    {
        var units = await db.BusinessUnits.Where(item => item.TenantId == tenantId).Select(item => item.Id).ToListAsync(cancellationToken);
        var parsed = new List<(int Number, string Status, string? Data, string? Errors)>();
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using var parser = new TextFieldParser(new StringReader(content.TrimStart('\uFEFF')))
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = true
        };
        parser.SetDelimiters(",");
        try
        {
            var header = parser.ReadFields();
            if (header is null || !header.SequenceEqual(Headers, StringComparer.Ordinal))
                throw new MetricValidationException("O cabeçalho deve seguir o modelo CSV disponibilizado na tela.");
            while (!parser.EndOfData)
            {
                if (parsed.Count >= MaxRows) throw new MetricValidationException("O CSV deve ter até 1000 linhas de dados.");
                var line = checked((int)parser.LineNumber);
                var fields = parser.ReadFields();
                var errors = new List<string>();
                if (fields is null || fields.Length != Headers.Length)
                {
                    parsed.Add((line, "rejected", null, JsonSerializer.Serialize(new[] { "Quantidade de campos inválida." })));
                    continue;
                }
                foreach (var index in new[] { 0, 1, 2, 7 })
                    if (string.IsNullOrWhiteSpace(fields[index]) || fields[index].Length > 160) errors.Add($"{Headers[index]} é obrigatório e aceita até 160 caracteres.");
                Guid? unitId = null;
                if (fields[3].Length > 0)
                {
                    if (!Guid.TryParse(fields[3], out var unit) || !units.Contains(unit)) errors.Add("unitId deve ser uma filial desta empresa.");
                    else unitId = unit;
                }
                if (!decimal.TryParse(fields[4], System.Globalization.NumberStyles.AllowLeadingSign | System.Globalization.NumberStyles.AllowDecimalPoint,
                    System.Globalization.CultureInfo.InvariantCulture, out var value) || Math.Abs(value) >= 10000000000000000m || decimal.Round(value, 8) != value)
                    errors.Add("value deve ser um decimal com ponto e até oito casas.");
                var startOk = DateOnly.TryParseExact(fields[5], "yyyy-MM-dd", out var start);
                var endOk = DateOnly.TryParseExact(fields[6], "yyyy-MM-dd", out var end);
                if (!startOk || !endOk || end < start) errors.Add("O período deve usar AAAA-MM-DD e ter fim igual ou posterior ao início.");
                var key = JsonSerializer.Serialize(new { name = fields[0].ToUpperInvariant(), dimension = fields[1].ToUpperInvariant(), measure = fields[2].ToUpperInvariant(), unitId, start, end });
                if (errors.Count == 0 && !keys.Add(key)) errors.Add("Indicador repetido para a mesma filial e período neste arquivo.");
                var data = errors.Count == 0 ? JsonSerializer.Serialize(new { name = fields[0], dimension = fields[1], measureUnit = fields[2], unitId, value, periodStart = start, periodEnd = end, source = fields[7] }) : null;
                parsed.Add((line, errors.Count == 0 ? "valid" : "rejected", data, errors.Count == 0 ? null : JsonSerializer.Serialize(errors)));
            }
        }
        catch (MalformedLineException) { throw new MetricValidationException("O CSV contém aspas ou linhas inválidas. Corrija o formato e tente novamente."); }
        if (parsed.Count == 0) throw new MetricValidationException("O CSV não contém linhas de dados.");

        return parsed.Select(row => new ValidatedMetricRow(row.Number, row.Status, row.Data, row.Errors)).ToList();
    }
}
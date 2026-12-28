using IcfHub.Api.Controllers;

namespace IcfHub.Api;

public sealed record DiagnosticPriority(string RuleVersion, string State, string? Action, string Reason,
    Guid DiagnosticId, Guid? UnitId, DateOnly PeriodStart, DateOnly PeriodEnd, Guid TemplateId, int TemplateVersion,
    Guid? DimensionId, string? DimensionName, Guid? QuestionId, Guid? RunId = null, int? Version = null,
    Guid? SelectedBy = null, DateTimeOffset? SelectedAt = null);
public sealed record SelectDiagnosticPriority(Guid RunId, Guid DimensionId, string Reason, int ExpectedVersion);
public sealed record DiagnosticPrioritySelection(Guid RunId, Guid DimensionId, int Version, Guid ActorId, string Reason, DateTimeOffset CreatedAt);

public static class DiagnosticPriorityRules
{
    public const string Version = "mvp-completeness-v1";

    public static DiagnosticPriority Evaluate(DiagnosticDetail detail)
    {
        DiagnosticPriority Result(string state, string? action, string reason, Guid? dimensionId = null,
            string? dimensionName = null, Guid? questionId = null) =>
            new(Version, state, action, reason, detail.Id, detail.UnitId, detail.PeriodStart, detail.PeriodEnd,
                detail.Template.Id, detail.Template.Version, dimensionId, dimensionName, questionId);

        // Published questionnaire order is the tie breaker. This is a data-completion task.
        foreach (var question in detail.Template.Questions)
        {
            if (!detail.Answers.Any(answer => answer.QuestionId == question.Id))
                return Result("complement", "answer", "Há uma pergunta sem resposta no questionário.", question.DimensionId, question.Dimension, question.Id);
            if (question.EvidenceRequired && !detail.EvidenceQuestionIds.Contains(question.Id))
                return Result("complement", "evidence", "A resposta exige evidência atual e ainda não possui uma válida.", question.DimensionId, question.Dimension, question.Id);
        }
        var empty = detail.Dimensions.FirstOrDefault(dimension => dimension.Questions == 0);
        if (empty is not null)
            return Result("insufficient", "catalog", "Há dimensão sem perguntas no modelo publicado. A base precisa ser complementada.", empty.Id, empty.Name);
        return Result("insufficient", null, "A cobertura disponível não determina uma prioridade de negócio. A metodologia de priorização aguarda validação.");
    }
}

using System.Net;
using System.Net.Http.Json;
using IcfHub.Api.Controllers;
using IcfHub.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace IcfHub.Api.Tests;

public sealed partial class IdentityHttpTests
{
    [PostgresFact]
    public async Task Diagnostic_drafts_resume_validate_and_isolate_tenants()
    {
        var version = new MethodologyVersion { Code = Guid.NewGuid().ToString(), Status = "draft" };
        var dimension = new Dimension { Code = Guid.NewGuid().ToString(), Name = "Dimensão fictícia" };
        var emptyDimension = new Dimension { Code = Guid.NewGuid().ToString(), Name = "Dimensão sem perguntas" };
        var mapping = new MethodologyDimension { MethodologyVersionId = version.Id, DimensionId = dimension.Id, Position = 1 };
        var emptyMapping = new MethodologyDimension { MethodologyVersionId = version.Id, DimensionId = emptyDimension.Id, Position = 2 };
        var template = new DiagnosticTemplate { MethodologyVersionId = version.Id, Name = "Modelo de teste", Version = 1, Status = "draft" };
        var question = new DiagnosticQuestion { DiagnosticTemplateId = template.Id, DimensionId = dimension.Id, Prompt = "Pergunta fictícia?", Position = 1, EvidenceRequired = true };
        var option = new DiagnosticOption { DiagnosticQuestionId = question.Id, Text = "Resposta fictícia", Position = 1 };
        var alternative = new DiagnosticOption { DiagnosticQuestionId = question.Id, Text = "Outra resposta fictícia", Position = 2 };
        await using (var admin = DatabaseFixture.Admin())
        {
            admin.AddRange(version, dimension, emptyDimension, mapping, emptyMapping, template, question, option, alternative);
            await admin.SaveChangesAsync();
            await admin.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_catalog.methodology_versions SET "Status" = 'published' WHERE "Id" = {version.Id}
                """);
            await admin.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_catalog.diagnostic_templates SET "Status" = 'published' WHERE "Id" = {template.Id}
                """);
            var frozen = await Assert.ThrowsAsync<PostgresException>(() => admin.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_catalog.diagnostic_questions SET "Prompt" = 'Alterada' WHERE "Id" = {question.Id}
                """));
            Assert.Equal(PostgresErrorCodes.CheckViolation, frozen.SqlState);
            await Assert.ThrowsAsync<PostgresException>(() => admin.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_catalog.diagnostic_options SET "Text" = 'Alterada' WHERE "Id" = {option.Id}
                """));
            await Assert.ThrowsAsync<PostgresException>(() => admin.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_catalog.diagnostic_templates SET "Name" = 'Alterado' WHERE "Id" = {template.Id}
                """));
            await Assert.ThrowsAsync<PostgresException>(() => admin.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_catalog.methodology_versions SET "Code" = 'alterado' WHERE "Id" = {version.Id}
                """));
            await Assert.ThrowsAsync<PostgresException>(() => admin.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_catalog.dimensions SET "Name" = 'Alterada' WHERE "Id" = {dimension.Id}
                """));
            await Assert.ThrowsAsync<PostgresException>(() => admin.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE hub_catalog.methodology_dimensions SET "Position" = 9 WHERE "Id" = {mapping.Id}
                """));
        }
        using var factory = Factory();
        using var owner = Client(factory);
        using var other = Client(factory);
        await SignInWorkspaceAccount(factory, owner);
        await SignInWorkspaceAccount(factory, other);
        var (tenant, path) = await BootstrapWorkspace(owner);
        var (_, otherPath) = await BootstrapWorkspace(other);
        var templates = (await owner.GetFromJsonAsync<List<DiagnosticTemplateDto>>(path + "/diagnostics/templates"))!;
        Assert.Contains(templates, item => item.Id == template.Id);
        using var created = await Post(owner, path + "/diagnostics", new CreateDiagnostic(template.Id, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)));
        created.EnsureSuccessStatusCode();
        var draft = (await created.Content.ReadFromJsonAsync<DiagnosticDetail>())!;
        Assert.Equal("draft", draft.Status);
        Assert.Equal(question.Id, draft.Progress.NextQuestionId);
        Assert.Equal("pending", draft.Dimensions.Single(item => item.Id == dimension.Id).Status);
        Assert.Equal("no_questions", draft.Dimensions.Single(item => item.Id == emptyDimension.Id).Status);
        var priorityPath = path + "/diagnostics/" + draft.Id + "/priority";
        var initialPriority = (await owner.GetFromJsonAsync<DiagnosticPriority>(priorityPath))!;
        Assert.Equal("answer", initialPriority.Action);
        Assert.Equal(question.Id, initialPriority.QuestionId);
        using var foreignPriority = await other.GetAsync(priorityPath);
        Assert.Equal(HttpStatusCode.Forbidden, foreignPriority.StatusCode);
        using var hiddenPriority = await other.GetAsync(otherPath + "/diagnostics/" + draft.Id + "/priority");
        Assert.Equal(HttpStatusCode.NotFound, hiddenPriority.StatusCode);
        using var incomplete = await Post(owner, path + "/diagnostics/" + draft.Id + "/complete", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, incomplete.StatusCode);
        using var wrong = await Post(owner, path + "/diagnostics/" + draft.Id + "/answers/" + question.Id, new AnswerDiagnostic(Guid.NewGuid(), null));
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        using var saved = await Post(owner, path + "/diagnostics/" + draft.Id + "/answers/" + question.Id, new AnswerDiagnostic(option.Id, null));
        saved.EnsureSuccessStatusCode();
        using var revised = await Post(owner, path + "/diagnostics/" + draft.Id + "/answers/" + question.Id, new AnswerDiagnostic(option.Id, null));
        revised.EnsureSuccessStatusCode();
        var resumed = (await owner.GetFromJsonAsync<DiagnosticDetail>(path + "/diagnostics/" + draft.Id))!;
        Assert.Equal(option.Id, Assert.Single(resumed.Answers).OptionId);
        Assert.Equal(1, resumed.Progress.Answered);
        Assert.Equal(1, resumed.Dimensions.Single(item => item.Id == dimension.Id).MissingEvidence);
        var evidencePriority = (await owner.GetFromJsonAsync<DiagnosticPriority>(priorityPath))!;
        Assert.Equal("evidence", evidencePriority.Action);
        Assert.Null(resumed.Progress.NextQuestionId);
        using var missingEvidence = await Post(owner, path + "/diagnostics/" + draft.Id + "/complete", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingEvidence.StatusCode);
        var evidencePath = path + "/diagnostics/" + draft.Id + "/questions/" + question.Id + "/evidence";
        var evidence = new AddDiagnosticEvidence("Registro fictício", "Relatório de teste", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        using var invalidPeriod = await Post(owner, evidencePath, evidence with { PeriodEnd = new DateOnly(2025, 1, 1) });
        Assert.Equal(HttpStatusCode.BadRequest, invalidPeriod.StatusCode);
        using var foreignEvidence = await Post(other, evidencePath, evidence);
        Assert.Equal(HttpStatusCode.Forbidden, foreignEvidence.StatusCode);
        using var added = await Post(owner, evidencePath, evidence);
        added.EnsureSuccessStatusCode();
        var evidenceDetail = (await added.Content.ReadFromJsonAsync<DiagnosticDetail>())!;
        Assert.Equal(question.Id, Assert.Single(evidenceDetail.Evidence).QuestionId);
        Assert.Contains(question.Id, evidenceDetail.EvidenceQuestionIds);
        using var changed = await Post(owner, path + "/diagnostics/" + draft.Id + "/answers/" + question.Id, new AnswerDiagnostic(alternative.Id, null));
        changed.EnsureSuccessStatusCode();
        var changedDetail = (await changed.Content.ReadFromJsonAsync<DiagnosticDetail>())!;
        Assert.False(Assert.Single(changedDetail.Evidence).IsCurrentAnswer);
        Assert.Empty(changedDetail.EvidenceQuestionIds);
        using var stale = await Post(owner, path + "/diagnostics/" + draft.Id + "/complete", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stale.StatusCode);
        using var currentEvidence = await Post(owner, evidencePath, evidence);
        currentEvidence.EnsureSuccessStatusCode();
        var currentDetail = (await currentEvidence.Content.ReadFromJsonAsync<DiagnosticDetail>())!;
        var currentId = currentDetail.Evidence.Single(item => item.IsCurrentAnswer).Id;
        using var correction = await Post(owner, evidencePath, evidence with { Description = "Correção fictícia", PreviousEvidenceId = currentId });
        correction.EnsureSuccessStatusCode();
        var correctedDetail = (await correction.Content.ReadFromJsonAsync<DiagnosticDetail>())!;
        Assert.True(correctedDetail.Evidence.Single(item => item.Id == currentId).IsSuperseded);
        Assert.Contains(correctedDetail.Evidence, item => item.PreviousEvidenceId == currentId && item.IsCurrentAnswer);
        using var duplicateCorrection = await Post(owner, evidencePath, evidence with { PreviousEvidenceId = currentId });
        Assert.Equal(HttpStatusCode.Conflict, duplicateCorrection.StatusCode);
        using var forbidden = await other.GetAsync(path + "/diagnostics/" + draft.Id);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        using var hidden = await other.GetAsync(otherPath + "/diagnostics/" + draft.Id);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        using var completed = await Post(owner, path + "/diagnostics/" + draft.Id + "/complete", new { });
        completed.EnsureSuccessStatusCode();
        Assert.Equal("completed", (await completed.Content.ReadFromJsonAsync<DiagnosticDetail>())!.Status);
        var completedPriority = (await owner.GetFromJsonAsync<DiagnosticPriority>(priorityPath))!;
        Assert.Equal("insufficient", completedPriority.State);
        Assert.Equal("catalog", completedPriority.Action);
        using var immutable = await Post(owner, path + "/diagnostics/" + draft.Id + "/answers/" + question.Id, new AnswerDiagnostic(option.Id, null));
        Assert.Equal(HttpStatusCode.Conflict, immutable.StatusCode);
        using var immutableEvidence = await Post(owner, evidencePath, evidence);
        Assert.Equal(HttpStatusCode.Conflict, immutableEvidence.StatusCode);
        var resultPath = path + "/diagnostics/" + draft.Id + "/results";
        using var foreignResult = await Post(other, resultPath, new { });
        Assert.Equal(HttpStatusCode.Forbidden, foreignResult.StatusCode);
        using var requested = await Post(owner, resultPath, new { });
        requested.EnsureSuccessStatusCode();
        var first = (await requested.Content.ReadFromJsonAsync<DiagnosticResultDto>())!;
        Assert.True(first.Provisional);
        using var repeated = await Post(owner, resultPath, new { });
        repeated.EnsureSuccessStatusCode();
        Assert.Equal(first.Id, (await repeated.Content.ReadFromJsonAsync<DiagnosticResultDto>())!.Id);
        DiagnosticResultDto? result = null;
        for (var attempt = 0; attempt < 40; attempt++)
        {
            result = (await owner.GetFromJsonAsync<List<DiagnosticResultDto>>(resultPath))!.Single();
            if (result.Status is "completed" or "failed") break;
            await Task.Delay(1000);
        }
        Assert.NotNull(result);
        Assert.Equal("completed", result.Status);
        Assert.Equal("mvp-coverage-v1", result.RuleVersion);
        Assert.Equal("covered", result.Dimensions.Single(item => item.Id == dimension.Id).Coverage.State);
        Assert.Equal("missing", result.Dimensions.Single(item => item.Id == emptyDimension.Id).Coverage.State);
        using var invalidPriority = await Post(owner, priorityPath, new SelectDiagnosticPriority(result.Id, emptyDimension.Id, "Teste", 0));
        Assert.Equal(HttpStatusCode.Conflict, invalidPriority.StatusCode);
        using var selectedPriority = await Post(owner, priorityPath, new SelectDiagnosticPriority(result.Id, dimension.Id, "Prioridade informada pelo gestor", 0));
        selectedPriority.EnsureSuccessStatusCode();
        var selected = (await selectedPriority.Content.ReadFromJsonAsync<DiagnosticPriority>())!;
        Assert.Equal("selected", selected.State);
        Assert.Equal(dimension.Id, selected.DimensionId);
        Assert.Equal(1, selected.Version);
        var goalsPath = path + "/diagnostics/" + draft.Id + "/goals";
        var goalInput = new CreateDiagnosticGoal("Meta fictícia", dimension.Id, new DateOnly(2026, 2, 1), new DateOnly(2026, 3, 1), 1);
        using var invalidGoal = await Post(owner, goalsPath, goalInput with { DueOn = new DateOnly(2026, 1, 1) });
        Assert.Equal(HttpStatusCode.BadRequest, invalidGoal.StatusCode);
        using var wrongGoalDimension = await Post(owner, goalsPath, goalInput with { DimensionId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.BadRequest, wrongGoalDimension.StatusCode);
        using var wrongGoalPriority = await Post(owner, goalsPath, goalInput with { PriorityVersion = 99 });
        Assert.Equal(HttpStatusCode.Conflict, wrongGoalPriority.StatusCode);
        using var foreignGoal = await Post(other, goalsPath, goalInput);
        Assert.Equal(HttpStatusCode.Forbidden, foreignGoal.StatusCode);
        using var goalResponse = await Post(owner, goalsPath, goalInput);
        goalResponse.EnsureSuccessStatusCode();
        var goal = (await goalResponse.Content.ReadFromJsonAsync<DiagnosticGoalDto>())!;
        Assert.Equal(dimension.Id, goal.DimensionId);
        Assert.Equal(1, goal.PriorityVersion);
        Assert.Single((await owner.GetFromJsonAsync<List<DiagnosticGoalDto>>(goalsPath))!);
        using var hiddenGoals = await other.GetAsync(otherPath + "/diagnostics/" + draft.Id + "/goals");
        Assert.Equal(HttpStatusCode.NotFound, hiddenGoals.StatusCode);
        using var stalePriority = await Post(owner, priorityPath, new SelectDiagnosticPriority(result.Id, dimension.Id, "Outra justificativa", 0));
        Assert.Equal(HttpStatusCode.Conflict, stalePriority.StatusCode);
        using var foreignSelection = await Post(other, priorityPath, new SelectDiagnosticPriority(result.Id, dimension.Id, "Teste", 0));
        Assert.Equal(HttpStatusCode.Forbidden, foreignSelection.StatusCode);
        var guidancePath = path + "/diagnostics/" + draft.Id + "/guidance";
        var guidance = (await owner.GetFromJsonAsync<DiagnosticGuidance>(guidancePath))!;
        Assert.Equal(1, guidance.PriorityVersion);
        Assert.NotEmpty(guidance.Recommendations);
        using var foreignGuidance = await other.GetAsync(guidancePath);
        Assert.Equal(HttpStatusCode.Forbidden, foreignGuidance.StatusCode);
        using var hiddenGuidance = await other.GetAsync(otherPath + "/diagnostics/" + draft.Id + "/guidance");
        Assert.Equal(HttpStatusCode.NotFound, hiddenGuidance.StatusCode);
        var followup = new CreateGuidanceFollowup(1, "Apoio ao diagnóstico", "Contexto fictício");
        using var staleGuidance = await Post(owner, guidancePath + "/support", followup with { PriorityVersion = 0 });
        Assert.Equal(HttpStatusCode.Conflict, staleGuidance.StatusCode);
        using var support = await Post(owner, guidancePath + "/support", followup);
        support.EnsureSuccessStatusCode();
        var supportResult = (await support.Content.ReadFromJsonAsync<GuidanceFollowup>())!;
        Assert.NotNull(supportResult.SupportId);
        using var repeatedSupport = await Post(owner, guidancePath + "/support", followup);
        repeatedSupport.EnsureSuccessStatusCode();
        Assert.Equal(supportResult.SupportId, (await repeatedSupport.Content.ReadFromJsonAsync<GuidanceFollowup>())!.SupportId);
        using var plan = await Post(owner, guidancePath + "/plan", followup);
        plan.EnsureSuccessStatusCode();
        var draftPlanId = (await plan.Content.ReadFromJsonAsync<GuidanceFollowup>())!.PlanId;
        Assert.NotNull(draftPlanId);
        var plansPath = path + "/diagnostics/" + draft.Id + "/plans";
        var assignees = (await owner.GetFromJsonAsync<List<PlanAssignee>>(plansPath + "/assignees"))!;
        Assert.Contains(assignees, item => item.Id == selected.SelectedBy);
        var action = new ConfigurePlanItem("Ação fictícia", "Executar análise", dimension.Id, selected.SelectedBy!.Value,
            DateTimeOffset.UtcNow.AddDays(-1), "Alta");
        var planInput = new ConfigureDiagnosticPlan("Plano fictício", goal.Id, 1, draftPlanId, [action]);
        using var invalidAssignee = await Post(owner, plansPath, planInput with { Items = [action with { AssigneeId = Guid.NewGuid() }] });
        Assert.Equal(HttpStatusCode.BadRequest, invalidAssignee.StatusCode);
        using var invalidActionDimension = await Post(owner, plansPath, planInput with { Items = [action with { DimensionId = Guid.NewGuid() }] });
        Assert.Equal(HttpStatusCode.BadRequest, invalidActionDimension.StatusCode);
        using var foreignPlan = await Post(other, plansPath, planInput);
        Assert.Equal(HttpStatusCode.Forbidden, foreignPlan.StatusCode);
        using var activated = await Post(owner, plansPath, planInput);
        activated.EnsureSuccessStatusCode();
        var activePlan = (await activated.Content.ReadFromJsonAsync<DiagnosticPlanDto>())!;
        Assert.Equal(draftPlanId, activePlan.Id);
        Assert.Equal("active", activePlan.Status);
        Assert.Equal(goal.Id, activePlan.GoalId);
        Assert.Equal(action.AssigneeId, Assert.Single(activePlan.Items).AssigneeId);
        Assert.Equal("Alta", Assert.Single(activePlan.Items).Priority);
        var executionPath = path + "/diagnostics/" + draft.Id + "/execution";
        var execution = (await owner.GetFromJsonAsync<List<ExecutedAction>>(executionPath))!;
        var executedItem = Assert.Single(execution);
        Assert.True(executedItem.CanExecute);
        Assert.Equal(action.AssigneeId, executedItem.AssigneeId);
        Assert.Equal("overdue", executedItem.ScheduleState);
        Assert.Equal("mvp-schedule-v1", executedItem.ScheduleRuleVersion);
        var itemPath = executionPath + "/" + executedItem.Id;
        using var noEvidence = await Post(owner, itemPath, new UpdateExecution("completed", "active", null));
        Assert.Equal(HttpStatusCode.BadRequest, noEvidence.StatusCode);
        using var foreignExecution = await Post(other, itemPath, new UpdateExecution("in_progress", "active", "Teste"));
        Assert.Equal(HttpStatusCode.Forbidden, foreignExecution.StatusCode);
        using var started = await Post(owner, itemPath, new UpdateExecution("in_progress", "active", "Evidência fictícia"));
        started.EnsureSuccessStatusCode();
        var startedItem = (await started.Content.ReadFromJsonAsync<ExecutedAction>())!;
        Assert.Equal("in_progress", startedItem.Status);
        Assert.Equal("Evidência fictícia", Assert.Single(startedItem.Evidence).Description);
        var inboxPath = path + "/notifications";
        var inbox = (await owner.GetFromJsonAsync<List<InboxItem>>(inboxPath))!;
        var notice = Assert.Single(inbox);
        Assert.Equal("pending", notice.Status);
        Assert.Equal(executedItem.Id, notice.ActionId);
        using var foreignNotice = await Post(other, inboxPath + "/" + notice.Id + "/deliver", new { });
        Assert.Equal(HttpStatusCode.Forbidden, foreignNotice.StatusCode);
        using var delivered = await Post(owner, inboxPath + "/" + notice.Id + "/deliver", new { });
        delivered.EnsureSuccessStatusCode();
        using var repeatedDelivery = await Post(owner, inboxPath + "/" + notice.Id + "/deliver", new { });
        repeatedDelivery.EnsureSuccessStatusCode();
        using var read = await Post(owner, inboxPath + "/" + notice.Id + "/read", new { });
        read.EnsureSuccessStatusCode();
        var readNotice = Assert.Single((await owner.GetFromJsonAsync<List<InboxItem>>(inboxPath))!);
        Assert.Equal("delivered", readNotice.Status);
        Assert.Equal(1, readNotice.Attempts);
        Assert.NotNull(readNotice.ReadAt);
        using var staleExecution = await Post(owner, itemPath, new UpdateExecution("completed", "active", null));
        Assert.Equal(HttpStatusCode.Conflict, staleExecution.StatusCode);
        await using (var catalog = DatabaseFixture.Admin())
        {
            var versionNumber = (await catalog.Set<XpRuleVersion>().Where(x => x.Code == "action_completed")
                .Select(x => (int?)x.Version).MaxAsync() ?? 0) + 1;
            catalog.Add(new XpRuleVersion { Code = "action_completed", Version = versionNumber, Status = "published",
                Points = 7, Criteria = "{\"trigger\":\"action_completed\",\"unlimited\":true}", PublishedAt = DateTimeOffset.UtcNow });
            await catalog.SaveChangesAsync();
        }
        using var finished = await Post(owner, itemPath, new UpdateExecution("completed", "in_progress", null));
        finished.EnsureSuccessStatusCode();
        var finishedItem = (await finished.Content.ReadFromJsonAsync<ExecutedAction>())!;
        Assert.Equal("completed", finishedItem.Status);
        Assert.Equal("none", finishedItem.ScheduleState);
        Assert.NotNull(finishedItem.CompletedAt);
        Assert.Single(finishedItem.Evidence);
        Assert.Equal(0, (await owner.GetFromJsonAsync<GamificationView>(path + "/gamification"))!.TotalXp);
        using var verifyXp = await Post(owner, itemPath + "/xp-review", new XpReview("approved", "Evidência conferida"));
        verifyXp.EnsureSuccessStatusCode();
        using var repeatXp = await Post(owner, itemPath + "/xp-review", new XpReview("approved", "Evidência conferida"));
        repeatXp.EnsureSuccessStatusCode();
        var game = (await owner.GetFromJsonAsync<GamificationView>(path + "/gamification"))!;
        Assert.Equal(7, game.TotalXp);
        Assert.Single(game.Missions);
        using var extraEvidence = await Post(owner, itemPath, new UpdateExecution("completed", "completed", "Complemento fictício"));
        extraEvidence.EnsureSuccessStatusCode();
        Assert.Equal(7, (await owner.GetFromJsonAsync<GamificationView>(path + "/gamification"))!.TotalXp);
        using var reverseXp = await Post(owner, itemPath + "/xp-review", new XpReview("reversed", "Revisão do teste"));
        reverseXp.EnsureSuccessStatusCode();
        Assert.Equal(0, (await owner.GetFromJsonAsync<GamificationView>(path + "/gamification"))!.TotalXp);
        using var hiddenExecution = await other.GetAsync(otherPath + "/diagnostics/" + draft.Id + "/execution");
        Assert.Equal(HttpStatusCode.NotFound, hiddenExecution.StatusCode);
        using var repeatActivation = await Post(owner, plansPath, planInput);
        Assert.Equal(HttpStatusCode.Conflict, repeatActivation.StatusCode);
        using var hiddenPlans = await other.GetAsync(otherPath + "/diagnostics/" + draft.Id + "/plans");
        Assert.Equal(HttpStatusCode.NotFound, hiddenPlans.StatusCode);
        using var foreignGuidanceWrite = await Post(other, guidancePath + "/support", followup);
        Assert.Equal(HttpStatusCode.Forbidden, foreignGuidanceWrite.StatusCode);
        Assert.Equal(2, (await owner.GetFromJsonAsync<DiagnosticGuidance>(guidancePath))!.Followups.Count);
        using var hiddenResult = await other.GetAsync(otherPath + "/diagnostics/" + draft.Id + "/results");
        Assert.Equal(HttpStatusCode.NotFound, hiddenResult.StatusCode);
        var reviewPath = path + "/diagnostics/" + draft.Id + "/reviews";
        using var foreignReview = await Post(other, reviewPath, new CreateDiagnosticReview(result.Id, "approved", "Teste", 0));
        Assert.Equal(HttpStatusCode.Forbidden, foreignReview.StatusCode);
        using var invalidReview = await Post(owner, reviewPath, new CreateDiagnosticReview(result.Id, "approved", " ", 0));
        Assert.Equal(HttpStatusCode.BadRequest, invalidReview.StatusCode);
        using var wrongRun = await Post(owner, reviewPath, new CreateDiagnosticReview(Guid.NewGuid(), "approved", "Teste", 0));
        Assert.Equal(HttpStatusCode.Conflict, wrongRun.StatusCode);
        using var review = await Post(owner, reviewPath, new CreateDiagnosticReview(result.Id, "changes_requested", "Revisar evidência", 0));
        review.EnsureSuccessStatusCode();
        var versionOne = (await review.Content.ReadFromJsonAsync<DiagnosticReviewVersion>())!;
        Assert.Equal(1, versionOne.Version);
        using var staleReview = await Post(owner, reviewPath, new CreateDiagnosticReview(result.Id, "approved", "Aprovação", 0));
        Assert.Equal(HttpStatusCode.Conflict, staleReview.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await Post(owner,reviewPath,new CreateDiagnosticReview(result.Id,"approved","Revisado",1))).StatusCode);
        var assessmentPath=path+"/diagnostics/"+draft.Id+"/assessments";
        (await Post(owner,assessmentPath,new AssessmentInput(result.Id,dimension.Id,"support","Relatório fictício","Evidência conferida"))).EnsureSuccessStatusCode();
        (await Post(owner,assessmentPath,new AssessmentInput(result.Id,dimension.Id,"no-counter","Revisão fictícia","Nenhuma contraprova encontrada"))).EnsureSuccessStatusCode();
        using var approval = await Post(owner, reviewPath, new CreateDiagnosticReview(result.Id, "approved", "Revisado", 1));
        approval.EnsureSuccessStatusCode();
        var approvedReview=(await approval.Content.ReadFromJsonAsync<DiagnosticReviewVersion>())!;
        (await Post(owner,assessmentPath+"/publish",new PublishAssessment(approvedReview.Id,"Publicação fictícia",true))).EnsureSuccessStatusCode();
        (await Post(owner,priorityPath,new SelectDiagnosticPriority(result.Id,dimension.Id,"Prioridade revisada",1))).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Conflict,(await Post(owner,assessmentPath+"/publish",
            new PublishAssessment(approvedReview.Id,"Prioridade alterada",true))).StatusCode);
        (await Post(owner,assessmentPath,new AssessmentInput(result.Id,dimension.Id,"counter","Fonte fictícia","Nova contraprova"))).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Conflict,(await Post(owner,assessmentPath+"/publish",
            new PublishAssessment(approvedReview.Id,"Tentativa após alteração",true))).StatusCode);
        using var renewed=await Post(owner,reviewPath,new CreateDiagnosticReview(result.Id,"approved","Nova evidência revisada",2));
        renewed.EnsureSuccessStatusCode();
        var renewedReview=(await renewed.Content.ReadFromJsonAsync<DiagnosticReviewVersion>())!;
        (await Post(owner,assessmentPath+"/publish",new PublishAssessment(renewedReview.Id,"Nova publicação",true))).EnsureSuccessStatusCode();
        var history = (await owner.GetFromJsonAsync<List<DiagnosticReviewVersion>>(reviewPath))!;
        Assert.Equal(new[] { 3, 2, 1 }, history.Select(item => item.Version));
        Assert.Equal("Revisar evidência", history[2].Reason);
        Assert.Equal(versionOne.ReviewerId, history[0].ReviewerId);
        using var hiddenReviews = await other.GetAsync(otherPath + "/diagnostics/" + draft.Id + "/reviews");
        Assert.Equal(HttpStatusCode.NotFound, hiddenReviews.StatusCode);
        using var noCoach = await owner.GetAsync(path + "/coach/runs");
        Assert.Equal(HttpStatusCode.Forbidden, noCoach.StatusCode);
        await using (var catalog = DatabaseFixture.Admin())
        {
            var coachPlan = new SubscriptionPlan { Code = Guid.NewGuid().ToString(), Name = "Plano Coach fictício" };
            var coachVersion = new SubscriptionPlanVersion { SubscriptionPlanId = coachPlan.Id, Version = 1,
                PublishedAt = DateTimeOffset.UtcNow, Capabilities = "{\"ai_coach\":{\"enabled\":true,\"limit\":null},\"diagnostics\":{\"enabled\":true,\"limit\":null},\"action_plans\":{\"enabled\":true,\"limit\":null}}" };
            catalog.AddRange(coachPlan, coachVersion, new TenantSubscription { TenantId = tenant.Id, SubscriptionPlanVersionId = coachVersion.Id,
                Status = "active", StartsAt = DateTimeOffset.UtcNow.AddMinutes(-1) });
            await catalog.SaveChangesAsync();
        }
        using var requestedCoach = await Post(owner, path + "/coach/runs", new RequestCoach(draft.Id, result.Id));
        requestedCoach.EnsureSuccessStatusCode();
        List<CoachRunView> coachRuns = [];
        for (var i = 0; i < 30; i++)
        {
            coachRuns = (await owner.GetFromJsonAsync<List<CoachRunView>>(path + "/coach/runs"))!;
            if (coachRuns.Any(x => x.Status == "completed" || x.Status == "failed")) break;
            await Task.Delay(1000);
        }
        var coach = Assert.Single(coachRuns);
        Assert.Equal("completed", coach.Status);
        Assert.Equal(result.Id, coach.Source!.DiagnosticRunId);
        Assert.Equal(5, coach.Drafts.Count);
        var draftSuggestion = Assert.Single(coach.Drafts, x => x.Kind == "goal");
        var applyPath = path + "/coach/drafts/" + draftSuggestion.Id + "/apply";
        var dates = new ApplyCoach(new DateOnly(2027, 1, 1), new DateOnly(2027, 2, 1));
        using var unapproved = await Post(owner, applyPath, dates);
        Assert.Equal(HttpStatusCode.Conflict, unapproved.StatusCode);
        using var reviewedCoach = await Post(owner, path + "/coach/drafts/" + draftSuggestion.Id + "/review", new ReviewCoach("approved", "Revisão fictícia"));
        reviewedCoach.EnsureSuccessStatusCode();
        using var appliedCoach = await Post(owner, applyPath, dates);
        appliedCoach.EnsureSuccessStatusCode();
        var appliedGoal = await appliedCoach.Content.ReadFromJsonAsync<Guid>();
        using var repeatedCoach = await Post(owner, applyPath, dates);
        repeatedCoach.EnsureSuccessStatusCode();
        Assert.Equal(appliedGoal, await repeatedCoach.Content.ReadFromJsonAsync<Guid>());
        foreach (var suggestion in coach.Drafts.Where(x => x.Kind != "goal"))
        {
            using var decision = await Post(owner, path + "/coach/drafts/" + suggestion.Id + "/review", new ReviewCoach("approved", "Revisão fictícia"));
            decision.EnsureSuccessStatusCode();
            using var applied = await Post(owner, path + "/coach/drafts/" + suggestion.Id + "/apply", dates with { PlanId = activePlan.Id });
            applied.EnsureSuccessStatusCode();
            Assert.NotEqual(Guid.Empty, await applied.Content.ReadFromJsonAsync<Guid>());
        }
        using var foreignCoach = await other.GetAsync(otherPath + "/coach/runs");
        Assert.Equal(HttpStatusCode.Forbidden, foreignCoach.StatusCode);
    }
}

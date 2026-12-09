using ScienceQuest.Domain.Learning;
namespace ScienceQuest.Application.LearningPlanning;
public sealed class InvalidLearningPlanException(string message) : Exception(message);
public sealed class LearningPlanValidator
{
    public void Validate(LearningPlan plan)
    {
        static void Require(bool ok, string message) { if (!ok) throw new InvalidLearningPlanException(message); }
        Require(plan.Objectives is { Count: >= 2 and <= 8 }, "Invalid objectives count");
        Require(plan.Prerequisites is { Count: >= 1 and <= 12 }, "Invalid prerequisites count");
        Require(plan.Dependencies is { Count: <= 30 }, "Too many dependencies");
        Require(plan.Diagnosis is not null, "Missing diagnosis");
        static bool Valid(string? s) => !string.IsNullOrWhiteSpace(s) && s.Length <= 400;
        Require(plan.Objectives.All(x => Valid(x.Id) && Valid(x.Description)), "Invalid objective");
        Require(plan.Prerequisites.All(x => Valid(x.Id) && Valid(x.Description)), "Invalid prerequisite");
        Require(plan.Objectives.Select(x => x.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() == plan.Objectives.Count, "Duplicate objective ID");
        Require(plan.Prerequisites.Select(x => x.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() == plan.Prerequisites.Count, "Duplicate prerequisite ID");
        Require(plan.Prerequisites.Select(x => x.Description.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == plan.Prerequisites.Count, "Duplicate prerequisite description");
        var ids = plan.Prerequisites.Select(x => x.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var edges = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var graph = ids.ToDictionary(x => x, _ => new List<string>(), StringComparer.OrdinalIgnoreCase);
        foreach (var e in plan.Dependencies)
        {
            Require(ids.Contains(e.FromId) && ids.Contains(e.ToId), "Unknown dependency endpoint");
            Require(!string.Equals(e.FromId,e.ToId,StringComparison.OrdinalIgnoreCase), "Self dependency");
            Require(edges.Add(e.FromId + "\u001f" + e.ToId), "Duplicate dependency");
            graph[e.FromId].Add(e.ToId);
        }
        var state = new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
        bool Visit(string id)
        {
            if (state.TryGetValue(id, out int v)) return v == 2;
            state[id] = 1;
            foreach (var next in graph[id])
            {
                if (state.TryGetValue(next, out int n) && n == 1) return false;
                if (!Visit(next)) return false;
            }
            state[id] = 2;
            return true;
        }
        foreach (var id in ids) Require(Visit(id), "Circular dependencies");
        Require(plan.Diagnosis.QuestionCount is >= 3 and <= 12 && Valid(plan.Diagnosis.Strategy), "Invalid diagnosis");
        Require(plan.Diagnosis.PrerequisiteIds is { Count: > 0 } && plan.Diagnosis.PrerequisiteIds.All(ids.Contains), "Invalid diagnosis prerequisite IDs");
        Require(plan.Diagnosis.PrerequisiteIds.Distinct(StringComparer.OrdinalIgnoreCase).Count() == plan.Diagnosis.PrerequisiteIds.Count, "Duplicate diagnosis IDs");
    }
}

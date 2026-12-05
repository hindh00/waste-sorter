namespace SortReviewApi.Models;

/// <summary>
/// Shape of one entry under rules.yaml's top-level "categories" map. This
/// API only ever reads rules.yaml — it is never the thing that writes it,
/// so there is exactly one editable source of truth for bin rules.
/// </summary>
public class RuleDefinition
{
    public required string Bin { get; set; }
    public List<string> Steps { get; set; } = [];
}

public class RulesFile
{
    public double ConfidenceThreshold { get; set; }
    public Dictionary<string, RuleDefinition> Categories { get; set; } = [];
}

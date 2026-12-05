namespace SortReviewApi.Tests;

/// <summary>Small stand-ins for the real rules.yaml / fallback_log.csv, kept
/// in code so tests never depend on the actual project files or their
/// current contents.</summary>
public static class TestFixtures
{
    public const string RulesYaml = """
        confidence_threshold: 0.65
        categories:
          can:
            bin: "Blue Bin (Recycling)"
            steps:
              - "Rinse it."
          other_unlabeled:
            bin: "Black Bin (Garbage)"
            steps:
              - "When in doubt, check locally."
        """;

    public const string FallbackLogCsv = """
        timestamp,image_id,predicted_category,confidence,bin,source,is_new_category,reasoning
        2026-01-01T00:00:00+00:00,img1.jpg,can,0.4,Blue Bin (Recycling),llm_fallback,False,Glare made it ambiguous.
        2026-01-02T00:00:00+00:00,img2.jpg,mystery_item,0.0,Black Bin (Garbage),llm_fallback,True,Not a known category.
        """;
}

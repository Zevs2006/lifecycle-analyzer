using System.Text.Json.Serialization;

namespace LifecycleAnalyzer
{
    public class Project
    {
        [JsonPropertyName("teamSize")]
        public int TeamSize { get; set; } = 1;

        [JsonPropertyName("budget")]
        public decimal Budget { get; set; } = 0m;

        [JsonPropertyName("timelineDays")]
        public int TimelineDays { get; set; } = 30;

        [JsonPropertyName("requirementsComplexity")]
        public string RequirementsComplexity { get; set; } = "medium"; // low, medium, high

        [JsonPropertyName("hasDocumentation")]
        public bool HasDocumentation { get; set; } = false;

        [JsonPropertyName("productType")]
        public string ProductType { get; set; } = "business"; // embedded, business, research

        [JsonPropertyName("notes")]
        public string Notes { get; set; } = string.Empty;
    }

    public class AnalysisResult
    {
        public System.Collections.Generic.List<string> RecommendedLifecycles { get; set; } = new();
        public int CmmiLevel { get; set; } = 1;
        public string CmmiLevelDescription { get; set; } = "Инициативный";
        public System.Collections.Generic.Dictionary<string, decimal> Scores { get; set; } = new();
    }
}

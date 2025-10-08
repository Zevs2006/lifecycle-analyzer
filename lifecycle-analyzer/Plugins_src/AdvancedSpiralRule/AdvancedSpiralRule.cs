using LifecycleAnalyzer;

public class AdvancedSpiralRule : ILifecycleRule
{
    public string? Evaluate(Project project, Config cfg)
    {
        if (project.RequirementsComplexity == "high" && project.Budget > 100000m)
        {
            return "Spiral";
        }

        if (project.ProductType == "research")
        {
            return "Spiral";
        }

        return null;
    }
}

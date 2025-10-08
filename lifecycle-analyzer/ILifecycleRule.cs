namespace LifecycleAnalyzer
{
    // Плагин должен реализовать этот интерфейс
    public interface ILifecycleRule
    {
        // Возвращает имя рекомендуемой модели (например, "Spiral", "Agile", "Waterfall") или null
        string? Evaluate(Project project, Config cfg);
    }
}

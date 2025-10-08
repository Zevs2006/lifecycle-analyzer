using System;
using System.Collections.Generic;
using System.Linq;

namespace LifecycleAnalyzer
{
    public class Analyzer
    {
        private readonly Config _config;
        private readonly IEnumerable<ILifecycleRule> _plugins;

        public Dictionary<string, string> StandardExplanations { get; } = new();

        public Analyzer(Config cfg, IEnumerable<ILifecycleRule> plugins)
        {
            _config = cfg ?? throw new ArgumentNullException(nameof(cfg));
            _plugins = plugins ?? Array.Empty<ILifecycleRule>();
            PopulateStandardExplanations();
        }

        private void PopulateStandardExplanations()
        {
            StandardExplanations["GOST19"] = "ГОСТ 19 требует структурированную документацию; подходит для предсказуемых и хорошо документированных проектов (каскадная модель).";
            StandardExplanations["ISO12207"] = "ISO/IEC 12207 определяет процессы жизненного цикла (управление, разработка, поддержка); рекомендованы модели обеспечивающие процессы контроля и подтверждения.";
            StandardExplanations["CMMI"] = "CMMI оценивает зрелость процессов: наличие управляемых процессов, метрик и улучшений повышают уровень.";
        }

        public AnalysisResult Analyze(Project p)
        {
            ValidateProject(p);

            var teamScore = NormalizeTeamSize(p.TeamSize);
            var budgetScore = NormalizeBudget(p.Budget);
            var timelineScore = NormalizeTimeline(p.TimelineDays);
            var complexityScore = NormalizeComplexity(p.RequirementsComplexity);

            var scores = new Dictionary<string, decimal>
            {
                ["teamSize"] = teamScore,
                ["budget"] = budgetScore,
                ["timeline"] = timelineScore,
                ["complexity"] = complexityScore
            };

            var weighted = teamScore * _config.Factors.TeamSize
                       + budgetScore * _config.Factors.Budget
                       + timelineScore * _config.Factors.Timeline
                       + complexityScore * _config.Factors.Complexity;

            var recommendations = new List<string>();

            if (teamScore <= 0.4m && timelineScore >= 0.6m && !p.HasDocumentation)
            {
                recommendations.Add("Agile");
                if (teamScore <= 0.25m) recommendations.Add("Scrum");
            }

            if (teamScore >= 0.7m && p.HasDocumentation && complexityScore <= 0.4m)
            {
                recommendations.Add("Waterfall");
            }

            if (complexityScore >= 0.7m || p.ProductType == "research" || p.ProductType == "embedded")
            {
                recommendations.Add("Spiral");
            }

            if (budgetScore <= 0.3m)
            {
                if (!recommendations.Contains("Agile")) recommendations.Add("Agile");
            }

            if (!recommendations.Any())
            {
                if (weighted >= 0.7m) recommendations.Add("Waterfall");
                else if (weighted >= 0.4m) recommendations.Add("Spiral");
                else recommendations.Add("Agile");
            }

            foreach (var plugin in _plugins)
            {
                try
                {
                    var pluginRec = plugin.Evaluate(p, _config);
                    if (!string.IsNullOrWhiteSpace(pluginRec) && !recommendations.Contains(pluginRec))
                        recommendations.Add(pluginRec);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Plugin error in {plugin.GetType().Name}: {ex.Message}");
                }
            }

            var cmmiLevel = EstimateCmmiLevel(p, scores, weighted);

            var result = new AnalysisResult
            {
                RecommendedLifecycles = recommendations.Distinct().ToList(),
                CmmiLevel = cmmiLevel,
                CmmiLevelDescription = CmmiDescription(cmmiLevel),
                Scores = scores.ToDictionary(k => k.Key, v => v.Value)
            };

            return result;
        }

        private static void ValidateProject(Project p)
        {
            if (p == null) throw new ArgumentNullException(nameof(p));
            if (p.TeamSize < 0) throw new ArgumentException("Размер команды не может быть отрицательным");
            if (p.Budget < 0) throw new ArgumentException("Бюджет не может быть отрицательным");
            if (p.TimelineDays <= 0) throw new ArgumentException("Сроки должны быть положительными");
            var allowedComplexity = new[] { "low", "medium", "high" };
            if (!Array.Exists(allowedComplexity, x => x == p.RequirementsComplexity)) throw new ArgumentException("Некорректный уровень сложности требований");
            var allowedTypes = new[] { "embedded", "business", "research" };
            if (!Array.Exists(allowedTypes, x => x == p.ProductType)) throw new ArgumentException("Некорректный тип продукта");
        }

        private static decimal NormalizeTeamSize(int n)
        {
            if (n <= 1) return 0m;
            if (n >= 50) return 1m;
            return (decimal)(n - 1) / (50 - 1);
        }

        private static decimal NormalizeBudget(decimal b)
        {
            if (b <= 1000m) return 0m;
            if (b >= 1_000_000m) return 1m;
            return (b - 1000m) / (1_000_000m - 1000m);
        }

        private static decimal NormalizeTimeline(int days)
        {
            if (days <= 7) return 1m;
            if (days >= 365) return 0m;
            return 1m - (decimal)(days - 7) / (365 - 7);
        }

        private static decimal NormalizeComplexity(string c)
        {
            return c switch
            {
                "low" => 0.0m,
                "medium" => 0.5m,
                "high" => 1.0m,
                _ => 0.5m
            };
        }

        private static int EstimateCmmiLevel(Project p, Dictionary<string, decimal> scores, decimal weighted)
        {
            int level = 1;

            if (p.HasDocumentation && scores["teamSize"] <= 0.8m) level = Math.Max(level, 2);

            if (p.HasDocumentation && scores["budget"] >= 0.3m && scores["timeline"] >= 0.3m) level = Math.Max(level, 3);

            if (weighted >= 0.6m && scores["budget"] >= 0.6m) level = Math.Max(level, 4);

            if (p.HasDocumentation && scores["budget"] >= 0.8m && scores["teamSize"] >= 0.7m)
                level = Math.Max(level, 5);

            if (p.ProductType == "research") level = Math.Min(level, 3);

            return level;
        }

        private static string CmmiDescription(int l)
        {
            return l switch
            {
                1 => "Инициативный",
                2 => "Управляемый",
                3 => "Определённый",
                4 => "Количественно управляемый",
                5 => "Оптимизирующий",
                _ => "Неизвестно"
            };
        }
    }
}

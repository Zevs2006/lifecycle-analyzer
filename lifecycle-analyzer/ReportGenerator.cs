using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace LifecycleAnalyzer
{
    public static class ReportGenerator
    {
        public static void GenerateReport(string path, Project p, Config cfg, AnalysisResult res, System.Collections.Generic.Dictionary<string, string> standardExplanations)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Отчёт анализа жизненного цикла");
            sb.AppendLine();
            sb.AppendLine($"Дата: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine("## Входные данные проекта");
            sb.AppendLine("```json");
            sb.AppendLine(JsonSerializer.Serialize(p, JsonOptions.Options));
            sb.AppendLine("```");
            sb.AppendLine();
            sb.AppendLine("## Конфигурация анализа (веса факторов)");
            sb.AppendLine("```json");
            sb.AppendLine(JsonSerializer.Serialize(cfg, JsonOptions.Options));
            sb.AppendLine("```");
            sb.AppendLine();
            sb.AppendLine("## Результат");
            sb.AppendLine($"**Рекомендованные модели ЖЦ:** {string.Join(", ", res.RecommendedLifecycles)}");
            sb.AppendLine();
            sb.AppendLine($"**Оценка CMMI:** Уровень {res.CmmiLevel} — {res.CmmiLevelDescription}");
            sb.AppendLine();
            sb.AppendLine("### Оценки факторов (0..1)");
            foreach (var kv in res.Scores)
            {
                sb.AppendLine($"- {kv.Key}: {kv.Value:F2}");
            }
            sb.AppendLine();
            sb.AppendLine("## Как стандарты повлияли на выбор модели (кратко)");
            foreach (var kv in standardExplanations)
            {
                sb.AppendLine($"### {kv.Key}");
                sb.AppendLine(kv.Value);
                sb.AppendLine();
            }
            sb.AppendLine("## Рекомендации");
            sb.AppendLine("- При низкой документации и небольших командах рассмотреть Agile/Scrum.");
            sb.AppendLine("- Для высоких рисков и исследовательских задач использовать спиральную модель.");
            sb.AppendLine();
            sb.AppendLine("## Примечания по плагинам");
            sb.AppendLine("- Загружены плагины из папки Plugins (если имеются).");
            sb.AppendLine();
            File.WriteAllText(path, sb.ToString());
        }
    }
}

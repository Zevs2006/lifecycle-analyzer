using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace LifecycleAnalyzer
{
    internal class Program
    {
        private static int Main(string[] args)
        {
            try
            {
                if (args.Length == 0)
                {
                    PrintHelp();
                    return 0;
                }

                var command = args[0].ToLowerInvariant();
                if (command == "analyze" || command == "analyse")
                {
                    string? inputPath = null;
                    for (var i = 1; i < args.Length; i++)
                    {
                        var a = args[i];
                        if (a == "--input" && i + 1 < args.Length)
                        {
                            inputPath = args[i + 1];
                            i++;
                        }
                        else if (a.StartsWith("--input=", StringComparison.OrdinalIgnoreCase))
                        {
                            inputPath = a.Split('=', 2)[1];
                        }
                    }

                    Project project;
                    if (!string.IsNullOrWhiteSpace(inputPath))
                    {
                        if (!File.Exists(inputPath))
                        {
                            Console.Error.WriteLine($"Ошибка: входной файл не найден: {inputPath}");
                            return 2;
                        }

                        var json = File.ReadAllText(inputPath);
                        project = JsonSerializer.Deserialize<Project>(json, JsonOptions.Options)
                                  ?? throw new Exception("Не удалось распарсить JSON проекта.");
                    }
                    else
                    {
                        project = InteractiveInput();
                    }

                    const string configPath = "analysis-config.json";
                    if (!File.Exists(configPath))
                    {
                        Console.WriteLine("Конфиг не найден — создаю файл analysis-config.json со значениями по умолчанию.");
                        File.WriteAllText(configPath, Config.DefaultJson);
                    }

                    var cfg = Config.Load(configPath);
                    var plugins = PluginLoader.LoadPlugins("Plugins");

                    var analyzer = new Analyzer(cfg, plugins);
                    var result = analyzer.Analyze(project);

                    Console.WriteLine();
                    Console.WriteLine("=== Результат анализа ===");
                    Console.WriteLine($"Рекомендованные модели ЖЦ: {string.Join(", ", result.RecommendedLifecycles)}");
                    Console.WriteLine($"Оценка CMMI: Уровень {result.CmmiLevel} — {result.CmmiLevelDescription}");
                    Console.WriteLine();
                    Console.WriteLine("Генерация отчёта report.md ...");
                    ReportGenerator.GenerateReport("report.md", project, cfg, result, analyzer.StandardExplanations);
                    Console.WriteLine("Готово.");

                    return 0;
                }

                Console.Error.WriteLine($"Неизвестная команда: {command}");
                PrintHelp();
                return 1;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Непредвиденная ошибка: {ex.Message}");
                Console.Error.WriteLine(ex.StackTrace);
                return 99;
            }
        }

        private static void PrintHelp()
        {
            Console.WriteLine("lifecycle-analyzer — анализатор выбора модели жизненного цикла и оценки CMMI");
            Console.WriteLine("Команды:");
            Console.WriteLine("  analyze --input <project.json>    Анализ проекта (если --input не задан, будет интерактивный ввод)");
            Console.WriteLine("Пример:");
            Console.WriteLine("  dotnet run -- analyze --input sample-projects/project_agile_candidate.json");
        }

        private static Project InteractiveInput()
        {
            Console.WriteLine("Интерактивный ввод данных проекта. Нажмите Enter чтобы оставить значение по умолчанию в скобках.");

            var teamSize = PromptInt("Размер команды (чел)", 5);
            var budget = PromptDecimal("Бюджет (в тех же единицах)", 50000m);
            var timelineDays = PromptInt("Сроки (дней)", 90);
            var complexity = PromptEnum("Сложность требований (low/medium/high)", new[] { "low", "medium", "high" }, "medium");
            var hasDocs = PromptBool("Наличие документации (y/n)", true);
            var productType = PromptEnum("Тип продукта (embedded/business/research)", new[] { "embedded", "business", "research" }, "business");

            return new Project
            {
                TeamSize = teamSize,
                Budget = budget,
                TimelineDays = timelineDays,
                RequirementsComplexity = complexity,
                HasDocumentation = hasDocs,
                ProductType = productType
            };
        }

        private static int PromptInt(string prompt, int def)
        {
            Console.Write($"{prompt} [{def}]: ");
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return def;
            return int.TryParse(s, out var v) ? v : def;
        }

        private static decimal PromptDecimal(string prompt, decimal def)
        {
            Console.Write($"{prompt} [{def}]: ");
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return def;
            return decimal.TryParse(s, out var v) ? v : def;
        }

        private static bool PromptBool(string prompt, bool def)
        {
            Console.Write($"{prompt} [{(def ? "y" : "n")}]: ");
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return def;
            s = s.Trim();
            return s.StartsWith('y') || s.StartsWith('t') || s.StartsWith('Y') || s.StartsWith('T');
        }

        private static string PromptEnum(string prompt, string[] allowed, string def)
        {
            Console.Write($"{prompt} [{def}]: ");
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return def;
            s = s.Trim().ToLowerInvariant();
            return allowed.Contains(s) ? s : def;
        }
    }
}

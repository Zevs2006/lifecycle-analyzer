using System;
using System.IO;
using System.Text.Json;

namespace LifecycleAnalyzer
{
    public class Config
    {
        public Factors Factors { get; set; } = new Factors();

        public static string DefaultJson => JsonSerializer.Serialize(new Config
        {
            Factors = new Factors
            {
                TeamSize = 0.3m,
                Budget = 0.2m,
                Timeline = 0.2m,
                Complexity = 0.3m
            }
        }, JsonOptions.Options);

        public static Config Load(string path)
        {
            var txt = File.ReadAllText(path);
            var cfg = JsonSerializer.Deserialize<Config>(txt, JsonOptions.Options);
            if (cfg == null) throw new Exception("Не удалось прочитать конфиг");
            var sum = cfg.Factors.TeamSize + cfg.Factors.Budget + cfg.Factors.Timeline + cfg.Factors.Complexity;
            if (sum <= 0) throw new Exception("Сумма весов должна быть больше нуля");
            return cfg;
        }
    }

    public class Factors
    {
        public decimal TeamSize { get; set; } = 0.3m;
        public decimal Budget { get; set; } = 0.2m;
        public decimal Timeline { get; set; } = 0.2m;
        public decimal Complexity { get; set; } = 0.3m;
    }
}

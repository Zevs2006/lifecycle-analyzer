using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace LifecycleAnalyzer
{
    public static class PluginLoader
    {
        public static IEnumerable<ILifecycleRule> LoadPlugins(string folder)
        {
            var list = new List<ILifecycleRule>();
            try
            {
                if (!Directory.Exists(folder)) return list;

                var dlls = Directory.GetFiles(folder, "*.dll");
                foreach (var dll in dlls)
                {
                    try
                    {
                        var asm = Assembly.LoadFrom(dll);
                        var types = asm.GetTypes().Where(t => typeof(ILifecycleRule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
                        foreach (var t in types)
                        {
                            try
                            {
                                if (Activator.CreateInstance(t) is ILifecycleRule inst)
                                {
                                    list.Add(inst);
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Не удалось создать экземпляр типа {t.FullName} из {dll}: {ex.Message}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка при загрузке плагина {dll}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузчика плагинов: {ex.Message}");
            }

            return list;
        }
    }
}

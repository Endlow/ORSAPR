using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

using SupportApp;

namespace StressTesting
{
    /// <summary>Выполняет серию построений и записывает результаты измерений.</summary>
    internal static class Program
    {
        /// <summary>Представляет структуру состояния памяти для Windows API.</summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct MEMORYSTATUSEX
        {
            /// <summary>Размер структуры в байтах.</summary>
            public uint dwLength;
            /// <summary>Процент используемой физической памяти.</summary>
            public uint dwMemoryLoad;
            /// <summary>Общий объём физической памяти в байтах.</summary>
            public ulong ullTotalPhys;
            /// <summary>Доступный объём физической памяти в байтах.</summary>
            public ulong ullAvailPhys;
            /// <summary>Максимальный объём фиксируемой памяти в байтах.</summary>
            public ulong ullTotalPageFile;
            /// <summary>Доступный объём фиксируемой памяти в байтах.</summary>
            public ulong ullAvailPageFile;
            /// <summary>Размер виртуального адресного пространства в байтах.</summary>
            public ulong ullTotalVirtual;
            /// <summary>Доступная виртуальная память в байтах.</summary>
            public ulong ullAvailVirtual;
            /// <summary>Зарезервированное поле Windows API.</summary>
            public ulong ullAvailExtendedVirtual;
        }

        /// <summary>Получает сведения о состоянии памяти Windows.</summary>
        /// <param name="lpBuffer">Структура для получения сведений о памяти.</param>
        /// <returns>Признак успешного получения сведений.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX
            lpBuffer);

        /// <summary>Вычисляет объём занятой физической памяти системы.</summary>
        /// <returns>Занятая физическая память системы в гибибайтах.</returns>
        private static double UsedRamGb()
        {
            var status = new MEMORYSTATUSEX();
            status.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            GlobalMemoryStatusEx(ref status);
            return (status.ullTotalPhys - status.ullAvailPhys) / 1073741824.0;
        }

        /// <summary>Суммирует процессорное время процессов с именем KOMPAS.</summary>
        /// <returns>Суммарное процессорное время найденных процессов в секундах.</returns>
        private static double KompasCpuSeconds()
        {
            double total = 0;
            foreach (Process process in Process.GetProcessesByName("KOMPAS"))
            {
                try
                {
                    total += process.TotalProcessorTime.TotalSeconds;
                }
                catch (Exception)
                {
                }
                finally
                {
                    process.Dispose();
                }
            }
            return total;
        }

        /// <summary>Запускает указанное число построений и сохраняет измерения.</summary>
        /// <param name="args">Аргументы командной строки; первый задаёт число построений.</param>
        [STAThread]
        private static void Main(string[] args)
        {
            int totalBuilds = args.Length > 0 ? int.Parse(args[0]) : 60;
            var parameters = SupportParameters.Default();
            string savePath = Path.Combine(Path.GetTempPath(),
                "SupportStress.m3d");
            string logPath =
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    "log.txt");

            using (var builder = new SupportBuilder())
            using (var writer = new StreamWriter(logPath, false))
            {
                double prevCpuSeconds = 0;
                var stopwatch = new Stopwatch();

                for (int i = 0; i < totalBuilds; i++)
                {
                    stopwatch.Restart();
                    builder.Build(parameters, savePath);
                    stopwatch.Stop();

                    double wallSeconds = stopwatch.Elapsed.TotalSeconds;
                    double cpuSeconds = KompasCpuSeconds();
                    double cpuDelta = cpuSeconds - prevCpuSeconds;
                    double cpuPercent = i == 0 ? 0 :
                        cpuDelta / wallSeconds * 100.0;
                    double ramGb = UsedRamGb();

                    writer.WriteLine(string.Format(
                        "{0}\t{1:hh\\:mm\\:ss}\t{2:F3}\t{3:F1}",
                        i + 1, stopwatch.Elapsed, ramGb, cpuPercent));
                    writer.Flush();

                    prevCpuSeconds = cpuSeconds;
                    Console.WriteLine("{0}\t{1:hh\\:mm\\:ss}\t{2:F3}\t{3:F1}",
                        i + 1, stopwatch.Elapsed, ramGb, cpuPercent);

                    builder.CloseModel();
                }
            }

            Console.WriteLine("Done: " + logPath);
        }
    }
}

using System;
using System.Diagnostics;
using Pz1.net;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("ПЗ1 — Обробка векторів (варіант №4)");
        Console.WriteLine("Кількість елементів за умовою x > 0");
        Console.WriteLine(new string('-', 66));

        // Тестові розміри (можеш змінити за потреби)
        int[] sizes = { 1_000_000, 5_000_000, 10_000_000 };

        // Кількість потоків: залежить від ядер, але не від розміру задачі
        int cores = Environment.ProcessorCount;
        int[] threadCounts = { 2, 4, cores, cores * 2 };

        var rnd = new Random();

        foreach (int size in sizes)
        {
            // Генерація даних у [-100;100]
            double[] v = new double[size];
            for (int i = 0; i < size; i++)
                v[i] = rnd.NextDouble() * 200 - 100;

            var analyzer = new VectorAnalyzer(v);

            // Однопотокова базова лінія
            var sw = Stopwatch.StartNew();
            int single = analyzer.CountIf(x => x > 0);
            sw.Stop();
            long t1 = sw.ElapsedMilliseconds;

            Console.WriteLine($"Розмір вектора: {size:N0}");
            Console.WriteLine($"[1 потік]    Кількість: {single}, Час: {t1} мс");
            Console.WriteLine(new string('-', 40));

            // Багатопотокові прогони
            foreach (int th in threadCounts)
            {
                sw.Restart();
                int multi = analyzer.CountIfMultiThread(th, x => x > 0);
                sw.Stop();
                long t2 = sw.ElapsedMilliseconds;
                double speedup = (double)t1 / Math.Max(1, t2);

                // контроль правильності результати мають збігатися
                if (multi != single)
                    Console.WriteLine($"УВАГА: розбіжність результатів! single={single}, multi={multi}");

                Console.WriteLine($"[{th,2} потоки] Кількість: {multi}, Час: {t2} мс, Прискорення: {speedup:F2}x");
            }

            Console.WriteLine(new string('-', 66));
        }

      
        Console.WriteLine("Натисніть Enter для виходу...");
        Console.ReadLine();
    }
}

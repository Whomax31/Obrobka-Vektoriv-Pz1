using System;
using System.Collections.Generic;
using System.Threading;

namespace Pz1.net
{
    public class VectorAnalyzer
    {
        private readonly double[] _vector;

        public VectorAnalyzer(double[] vector)
        {
            _vector = vector ?? throw new ArgumentNullException(nameof(vector));
        }

        // Однопотокова версія
        public int CountIf(Func<double, bool> condition)
        {
            if (condition == null) throw new ArgumentNullException(nameof(condition));
            int count = 0;
            foreach (var x in _vector)
                if (condition(x)) count++;
            return count;
        }

        // Багатопотокова версія 
        public int CountIfMultiThread(int threadCount, Func<double, bool> condition)
        {
            if (threadCount <= 0) throw new ArgumentException("Кількість потоків має бути > 0.", nameof(threadCount));
            if (condition == null) throw new ArgumentNullException(nameof(condition));

            int n = _vector.Length;
            int chunk = (int)Math.Ceiling((double)n / threadCount);

            int total = 0;
            var threads = new List<Thread>(threadCount);

            for (int t = 0; t < threadCount; t++)
            {
                int start = t * chunk;
                int end = Math.Min(start + chunk, n);
                if (start >= n) break;

                var th = new Thread(() =>
                {
                    int local = 0;
                    for (int i = start; i < end; i++)
                        if (condition(_vector[i])) local++;

                    Interlocked.Add(ref total, local); // потокобезопасное суммирование
                });

                threads.Add(th);
                th.Start();
            }

            foreach (var th in threads) th.Join();
            return total;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading;

namespace SysTask.ThreadLifecycleManager.Sources.Infrastructure
{
    internal class NumberGenerators
    {
        public static IEnumerable<long> GetPrimes(int start, int? end, CancellationToken token, ManualResetEventSlim pauseEvent)
        {
            for (int i = start; !end.HasValue || i <= end.Value; i++)
            {
                token.ThrowIfCancellationRequested();
                pauseEvent.Wait(token);

                if (IsPrime(i)) yield return i;
            }
        }

        public static IEnumerable<long> GetFibonacci(int? count, CancellationToken token, ManualResetEventSlim pauseEvent)
        {
            long a = 0, b = 1;
            int current = 0;
            while (!count.HasValue || current < count.Value)
            {
                token.ThrowIfCancellationRequested();
                pauseEvent.Wait(token);

                yield return a;
                long next = a + b;
                a = b;
                b = next;
                current++;
            }
        }

        private static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }
    }

}




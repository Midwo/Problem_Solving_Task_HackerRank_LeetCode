using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_1117
    {
        ////(1117.) Building H2O (MEDIUM)
        public class H2O
        {
            private SemaphoreSlim _semaphoreO;
            private SemaphoreSlim _semaphoreH;
            private int _counter;

            public H2O()
            {
                _semaphoreO = new SemaphoreSlim(1, 1);
                _semaphoreH = new SemaphoreSlim(0, 1);
                _counter = 0;
            }

            public void Hydrogen(Action releaseHydrogen)
            {
                _semaphoreH.Wait();

                _counter++;

                releaseHydrogen();

                if (_counter % 2 == 0)
                {
                    // releaseHydrogen() outputs "H". Do not change or remove this line.
                    _semaphoreO.Release();
                }
                else
                {
                    _semaphoreH.Release();
                }
            }

            public void Oxygen(Action releaseOxygen)
            {
                _semaphoreO.Wait();

                // releaseOxygen() outputs "O". Do not change or remove this line.
                releaseOxygen();

                _semaphoreH.Release();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_1116
    {
        ////(1116.) Print Zero Even Odd (MEDIUM)
        public class ZeroEvenOdd
        {
            private int n;
            private int _number;
            private SemaphoreSlim _semaphoreZero;
            private SemaphoreSlim _semaphoreEven;
            private SemaphoreSlim _semaphoreOdd;
            public ZeroEvenOdd(int n)
            {
                _number = 1;
                this.n = n;

                _semaphoreZero = new SemaphoreSlim(1,1);
                _semaphoreEven = new SemaphoreSlim(0,1);
                _semaphoreOdd = new SemaphoreSlim(0,1);
            }

            // printNumber(x) outputs "x", where x is an integer.
            public void Zero(Action<int> printNumber)
            {

                while(_number <= n)
                {
                    _semaphoreZero.Wait();
                    if (_number > n) break;

                    printNumber(0);

                    if (_number % 2 == 0)
                        _semaphoreEven.Release();
                    else
                        _semaphoreOdd.Release();
                }

                _semaphoreOdd.Release();
                _semaphoreEven.Release();
                _semaphoreZero.Release();
            }

            public void Even(Action<int> printNumber)
            {
                while (_number <= n)
                {
                    _semaphoreEven.Wait();

                    if (_number > n) break;

                    printNumber(_number++);
                    _semaphoreZero.Release();
                }
            }

            public void Odd(Action<int> printNumber)
            {
                while (_number <= n)
                {
                    _semaphoreOdd.Wait();

                    if (_number > n) break;

                    printNumber(_number++);
                    _semaphoreZero.Release();
                }
            }
        }
    }
}

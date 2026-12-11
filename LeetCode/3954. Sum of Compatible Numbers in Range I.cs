using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_3954
    {
        ////(3954.) Sum of Compatible Numbers in Range I (EASY)
        public int SumOfGoodIntegers(int n, int k)
        {
            int sumOfGoodInt = 0;

            int x = Math.Max(1, n - k);

            for (; x <= n + k; x++)
            {
                if ((n & x) == 0)
                {
                    sumOfGoodInt += x;
                }
            }

            return sumOfGoodInt;
        }
    }
}

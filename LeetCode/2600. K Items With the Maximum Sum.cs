using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_2600
    {
        ////(2600.) K Items With the Maximum Sum (EASY)
        public int KItemsWithMaximumSum(int numOnes, int numZeros, int numNegOnes, int k)
        {
            int sum = 0;

            int min = Math.Min(k, numOnes);
            k -= min;
            sum += min;

            min = Math.Min(k, numZeros);
            k -= min;

            min = Math.Min(k, numNegOnes);
            k -= min;
            sum -= min;

            return sum;
        }
    }
}

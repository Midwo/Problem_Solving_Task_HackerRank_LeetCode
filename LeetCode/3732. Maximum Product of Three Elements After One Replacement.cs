using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_3732
    {
        ////(3732.) Maximum Product of Three Elements After One Replacement (MEDIUM)
        public long MaxProduct(int[] nums)
        {
            int firstMax = 0;
            int secondMax = 0;

            foreach(int value in nums)
            {
                int absValue = Math.Abs(value);
                if (firstMax < absValue)
                {
                    secondMax = firstMax;
                    firstMax = absValue;
                }
                else if (secondMax < absValue)
                    secondMax = absValue;
            }

            return (long)firstMax * secondMax * 100000;
        }
    }
}

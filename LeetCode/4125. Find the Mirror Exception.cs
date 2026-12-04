using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_4125
    {
        ////(4125.) Find the Mirror Exception (EASY)
        public int FindMirrorException(int[] nums)
        {
            int mirrowException = -1;

            HashSet<int> uniqueNums = new HashSet<int>(nums);

            foreach (int num in uniqueNums) 
            { 
                int copyNumber = num;
                int reverseNumber = 0;
                int multiplier = 1;
                while (copyNumber > 0)
                {
                    int temp = copyNumber % 10;
                    reverseNumber = temp + reverseNumber * multiplier;
                    multiplier *= 10;
                    copyNumber /= 10;
                }

                if (!uniqueNums.Contains(reverseNumber))
                {
                    return num;
                }
            }

            return mirrowException;
        }
    }
}

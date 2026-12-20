using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_2104
    {
        ////(2104.) Sum of Subarray Ranges (MEDIUM)
        public long SubArrayRanges(int[] nums)
        {
            long sumOfAllRanges = 0;

            for (int indexStart = 0; indexStart < nums.Length - 1; indexStart++)
            {
                int max = Math.Max(nums[indexStart], nums[indexStart + 1]);
                int min = Math.Min(nums[indexStart], nums[indexStart + 1]);

                sumOfAllRanges += max - min;

                for (int indexEnd = indexStart + 2; indexEnd < nums.Length; indexEnd++)
                {
                    int temp = nums[indexEnd];

                    max = max < temp ? temp : max;
                    min = min > temp ? temp : min;

                    sumOfAllRanges += max - min;
                }
            }

            return sumOfAllRanges;
        }
    }
}

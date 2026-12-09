using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_4120
    {
        public int CountDominantElements(int[] nums)
        {
            int length = nums.Length;

            if (length == 1)
                    return 1;

            int countDominant = 0;

            if (nums[0] >= nums[1])
                countDominant++;
            if (nums[length - 1] >= nums[length - 2])
                countDominant++;

            for (int index = 1; index < length-1; index++)
            {
                if ((long)nums[index] + nums[index] >= (long)nums[index - 1] + (long)nums[index + 1])
                    countDominant++;
            }

            return countDominant;
        }
    }
}

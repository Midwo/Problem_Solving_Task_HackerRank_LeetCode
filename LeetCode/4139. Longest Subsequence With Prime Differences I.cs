using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_4139
    {
        ////(4139.) Longest Subsequence With Prime Differences I (EASY)
        public int LongestGoodSubsequence(int[] nums)
        {
            if(nums.Length % 2 == 0)
            {
                return nums.Length / 2+1;
            }
            else
            {
                return nums.Length / 2;
            }
        }
    }
}

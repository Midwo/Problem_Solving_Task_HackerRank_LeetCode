using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_3936
    {
        ////(3936.) Minimum Swaps to Move Zeros to End (EASY)
        public int MinimumSwaps(int[] nums)
        {
            int countSwap = 0;

            int l = 0;
            int r = nums.Length-1;
            bool searchZero = false;

            while ( l < r)
            {
                if (nums[l] > 0 && !searchZero)
                {
                    l++;
                }
                else if (nums[r] == 0 && !searchZero)
                {
                    r--;
                }
                else if (nums[l] == 0 && searchZero)
                {
                    countSwap++;
                    searchZero = false;
                    l++;
                    r--;
                }
                else if (nums[l] == 0 && nums[r] > 0) 
                {
                    searchZero = true;
                }

            }

            return countSwap;
        }
    }
}

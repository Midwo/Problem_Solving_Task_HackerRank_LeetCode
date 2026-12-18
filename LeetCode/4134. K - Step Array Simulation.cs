using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_4134
    {
        ////(4134.) K - Step Array Simulation (EASY)
        public int[] SimulateArray(int[] nums, int k)
        {
            for (int i = 0; i < k; i++)
            {
                int[] updated = new int[nums.Length];

                for (int index = 0; index < nums.Length; index++)
                {
                    updated[index] = nums[index];

                    if (index > 0 && nums[index] > nums[index - 1])
                    {
                        updated[index]++;
                    }
                    if (index < nums.Length - 1 && nums[index] <= nums[index + 1])
                    {
                        updated[index]--;
                    }
                }

                nums = updated;
            }

            return nums;
        }
    }
}

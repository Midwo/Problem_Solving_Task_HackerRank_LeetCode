using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_4144
    {
        ////(4144.) Sum of Subarray Extremum Ratios I (EASY)
        public double ExtremumRatioSum(int[] nums)
        {
            double result = nums.Length;

            for(int indexStart = 0; indexStart < nums.Length-1; indexStart++)
            {
                double min = nums[indexStart];
                double max = min;

                for(int nextIndex = indexStart+1; nextIndex < nums.Length; nextIndex++)
                {
                    double currValue = nums[nextIndex];

                    min = min > currValue ? currValue : min;
                    max = max < currValue ? currValue : max;

                    result += max / min;
                }
            }

            return result;
        }
    }
}

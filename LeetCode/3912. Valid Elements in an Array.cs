using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_3912
    {
        ////(3912.) Valid Elements in an Array (EASY)
        public IList<int> FindValidElements(int[] nums)
        {
            IList<int> result = new List<int>();
            int count = nums.Length;
            int leftMax = nums[0];
            result.Add(leftMax);

            if(count == 1)
            {
                return result;
            }

            int[] rightMaxValue = new int[count];
            int currMax = int.MinValue;

            for(int index = count-1; index >= 0; index--)
            {
                currMax = Math.Max(currMax, nums[index]);
                rightMaxValue[index] = currMax;
            }

            for(int index = 1; index <= count-2; index++)
            {
                int currValue = nums[index];

                if(currValue > rightMaxValue[index+1])
                    result.Add(currValue);
                else if(currValue > leftMax)
                    result.Add(currValue);

                leftMax = Math.Max(leftMax, currValue);
            } 

            result.Add(nums[count - 1]);

            return result;
        }
    }
}

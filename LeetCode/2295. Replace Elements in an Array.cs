using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_2295
    {
        ////(2295.) Replace Elements in an Array (MEDIUM)
        public int[] ArrayChange(int[] nums, int[][] operations)
        {
            Dictionary<int, int> dictValueIndex = new Dictionary<int, int>();

            for (int index = 0; index < nums.Length; index++)
            {
                dictValueIndex.Add(nums[index], index);
            }

            for (int index = 0; index < operations.Length; index++)
            {
                int valueExists = operations[index][0];
                int newValue = operations[index][1];

                dictValueIndex.Add(newValue, dictValueIndex[valueExists]);
                dictValueIndex.Remove(valueExists);
            }

            foreach (var item in dictValueIndex)
            {
                nums[item.Value] = item.Key;
            }

            return nums;
        }
    }
}

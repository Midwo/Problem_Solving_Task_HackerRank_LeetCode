using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_3738
    {
        ////(3738.) Longest Non-Decreasing Subarray After Replacing at Most One Element (MEDIUM)
        public int LongestSubarray(int[] nums)
        {
            int maxLongestSubarray = 0;
            int length = nums.Length;
            int[] lengthPrefixNoDecreasing = new int[length];
            int[] lengthSuffixNoDecreasing = new int[length];

            int lastPrefixValue = int.MaxValue;
            int lengthPrefix = 0; 
            int lastSuffixValue = int.MinValue;
            int lengthSuffix = 0;

            for (int index = 0; index < length; index++)
            {
                int temp = nums[index];

                if(lastPrefixValue <= temp)
                {
                    lengthPrefix++;
                    lengthPrefixNoDecreasing[index] = lengthPrefix;
                }
                else
                {
                    lengthPrefixNoDecreasing[index] = 1;
                    lengthPrefix = 1;
                }

                lastPrefixValue = temp;
                temp = nums[length-1-index];

                if(lastSuffixValue >= temp)
                {
                    lengthSuffix++;
                    lengthSuffixNoDecreasing[length - 1 - index] = lengthSuffix;
                }
                else
                {
                    lengthSuffixNoDecreasing[length - 1 - index] = 1;
                    lengthSuffix = 1;
                }

                lastSuffixValue = temp;
            }

            if (lengthPrefixNoDecreasing[length - 1] == length)
                return lengthPrefixNoDecreasing[length - 1];

            for (int index = 0; index < length; index++)
            {
                int currMax = 0;

                if (index -1 >= 0 && index + 1 < length && nums[index-1] <= nums[index+1])
                {
                    currMax = lengthPrefixNoDecreasing[index - 1] + 1 + lengthSuffixNoDecreasing[index + 1];
                }
                else if(index - 1 >= 0 && index + 1 < length)
                {
                    currMax = Math.Max(lengthPrefixNoDecreasing[index], lengthSuffixNoDecreasing[index]) + 1;
                }
                else if (index == 0)
                { 
                    currMax = lengthSuffixNoDecreasing[0]+1;
                }
                else if (index + 1 == length)
                {
                    currMax = lengthPrefixNoDecreasing[length - 1]+1; 
                }

                maxLongestSubarray = Math.Max(currMax, maxLongestSubarray);
            }

            return maxLongestSubarray;
        }
    }
}

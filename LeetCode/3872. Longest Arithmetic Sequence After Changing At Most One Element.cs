using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_3872
    {
        ////(3872.) Longest Arithmetic Sequence After Changing At Most One Element (MEDIUM)
        public int LongestArithmetic(int[] nums)
        {
            int maxLongestSubarray = 0;
            int length = nums.Length;
            int[] lengthPrefixNoDecreasing = new int[length];
            int[] lengthSuffixNoDecreasing = new int[length];

            int lastPrefixValue = nums[1];
            int lengthPrefix = 2;
            int diffPrefix = lastPrefixValue - nums[0];
            int lastSuffixValue = nums[length-2];
            int lengthSuffix = 2;
            int diffSuffix = nums[length - 1] - lastSuffixValue;

            lengthPrefixNoDecreasing[0] = 1;
            lengthPrefixNoDecreasing[1] = 2;
            lengthSuffixNoDecreasing[length - 1] = 1;
            lengthSuffixNoDecreasing[length - 2] = 2;

            for (int index = 2; index < length; index++)
            {
                int temp = nums[index];

                if (temp - lastPrefixValue == diffPrefix)
                {
                    lengthPrefix++;
                    lengthPrefixNoDecreasing[index] = lengthPrefix;
                }
                else
                {
                    diffPrefix = temp - lastPrefixValue;
                    lengthPrefixNoDecreasing[index] = 2;
                    lengthPrefix = 2;
                }

                lastPrefixValue = temp;
                temp = nums[length - 1 - index];

                if (lastSuffixValue - temp == diffSuffix)
                {
                    lengthSuffix++;
                    lengthSuffixNoDecreasing[length - 1 - index] = lengthSuffix;
                }
                else
                {
                    diffSuffix = lastSuffixValue - temp;
                    lengthSuffixNoDecreasing[length - 1 - index] = 2;
                    lengthSuffix = 2;
                }

                lastSuffixValue = temp;
            }

            if (lengthPrefixNoDecreasing[length - 1] == length)
                return lengthPrefixNoDecreasing[length - 1];

            for (int index = 0; index < length; index++)
            {
                int currMax = 0;

                if (index - 2 >= 0 && index + 2 < length && nums[index - 1]-nums[index-2] == nums[index + 2] - nums[index+1])
                {
                    int diff = nums[index - 1] - nums[index - 2];
                    if (nums[index-1] + diff + diff == nums[index + 1])
                    {
                        currMax = lengthPrefixNoDecreasing[index - 1] + 1 + lengthSuffixNoDecreasing[index + 1];
                    }
                    else
                    {
                        currMax = Math.Max(lengthPrefixNoDecreasing[index - 1], lengthSuffixNoDecreasing[index + 1]) + 1;
                    }
                }
                else if (index - 2 >= 0 && index + 2 < length)
                {
                    int diffLeft = nums[index -1] - nums[index - 2];
                    int diffRight = nums[index + 2] - nums[index +1];
                    currMax = Math.Max(lengthPrefixNoDecreasing[index - 1], lengthSuffixNoDecreasing[index + 1]) + 1;

                    if (nums[index-1]+diffLeft+diffLeft == nums[index+1])
                    {
                        currMax =  Math.Max(currMax, lengthPrefixNoDecreasing[index - 1] + 2);
                    }

                    if (nums[index + 1] - diffRight - diffRight == nums[index - 1])
                    {
                        currMax = Math.Max(currMax, lengthSuffixNoDecreasing[index + 1]+2);
                    }

                }
                else if (index == 1)
                {
                    int diffRight = nums[index + 2] - nums[index + 1];
                    currMax = lengthSuffixNoDecreasing[index + 1] + 1;

                    if (nums[index + 1] - diffRight - diffRight == nums[index - 1])
                    {
                        currMax = lengthSuffixNoDecreasing[index + 1] + 2;
                    }
                }
                else if (index == length - 2)
                {
                    int diffLeft = nums[index - 1] - nums[index - 2];
                    currMax = lengthPrefixNoDecreasing[index - 1] + 1;

                    if (nums[index - 1] + diffLeft + diffLeft == nums[index + 1])
                    {
                        currMax = lengthPrefixNoDecreasing[index - 1] + 2;
                    }
                }
                else if (index == 0)
                {
                    currMax = lengthSuffixNoDecreasing[1] + 1;
                }
                else if (index + 1 == length)
                {
                    currMax = lengthPrefixNoDecreasing[length - 2] + 1;
                }

                maxLongestSubarray = Math.Max(currMax, maxLongestSubarray);
            }

            return maxLongestSubarray;
        }
    }
}

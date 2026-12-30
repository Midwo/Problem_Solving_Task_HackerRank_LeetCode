using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_2972
    {
        ////(2972.) Count the Number of Incremovable Subarrays II (HARD)
        public long IncremovableSubarrayCount(int[] nums)
        {
            bool[] leftStatus = new bool[nums.Length];
            bool[] rightStatus = new bool[nums.Length];
            long subArrayCount = 0;
            int lastValue = int.MinValue;

            for (int index = 0; index < nums.Length; index++)
            {
                int currValue = nums[index];
                if (currValue > lastValue)
                {
                    leftStatus[index] = true;
                }
                else
                {
                    break;
                }
                lastValue = currValue;
            }

            lastValue = int.MaxValue;
            int lastRightIndex = nums.Length - 1;
            for (; lastRightIndex >= 0; lastRightIndex--)
            {
                int currValue = nums[lastRightIndex];
                if (currValue < lastValue)
                {
                    rightStatus[lastRightIndex] = true;
                }
                else
                {
                    break;
                }
                lastValue = currValue;
            }

            for (int indexStart = 0; indexStart < nums.Length; indexStart++)
            {
                if (indexStart > 0 && !leftStatus[indexStart - 1]) break;
                int indexEnd = Math.Max(lastRightIndex - 1, indexStart);
                for (; indexEnd < nums.Length; indexEnd++)
                {
                    if (indexEnd == nums.Length - 1)
                    {
                        subArrayCount++;
                    }
                    else if (indexStart == 0)
                    {
                        if (rightStatus[indexEnd + 1])
                        {
                            subArrayCount += nums.Length - indexEnd;
                            break;
                        }
                    }
                    else
                    {
                        if (rightStatus[indexEnd + 1] && nums[indexStart - 1] < nums[indexEnd + 1])
                        {
                            subArrayCount += nums.Length - indexEnd;
                            break;
                        }
                    }
                }
            }

            return subArrayCount;
        }
    }
}

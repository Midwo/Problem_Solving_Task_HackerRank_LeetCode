using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_2086
    {
        ////(2086.) Minimum Number of Food Buckets to Feed the Hamsters (MEDIUM)
        public int MinimumBuckets(string hamsters)
        {
            int minBuckets = 0;
            int length = hamsters.Length;
            int lastIndexBucket = -2;

            for (int index = 0; index < length; index++) 
            {
                if (hamsters[index] == 'H')
                {
                    if (lastIndexBucket == index - 1)
                        continue;

                    if (index + 1 < length && hamsters[index + 1] == '.')
                    {
                        lastIndexBucket = index + 1;
                        minBuckets++;
                    }
                    else if (index > 0 && hamsters[index - 1] == '.')
                    {
                        lastIndexBucket = index - 1;
                        minBuckets++;
                    }
                    else
                    {
                        return -1;
                    }
                }
            }

            return minBuckets;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_4158
    {
        ////(4158.) Sum of Integer Scores (EASY)
        public int ScoresSum(int[] nums)
        {
            int scoreSum = 0;

            foreach (int num in nums) 
            {
                int copyNum = num;
                int[] count = new int[10];

                while (copyNum > 0) 
                { 
                    int rest = copyNum%10;
                    count[rest]++;
                    copyNum /= 10;
                }
            
                for(int i = 1; i < 10; i++)
                {
                    if (count[i] >= 2)
                        scoreSum += i * count[i];
                }
            }

            return scoreSum;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_4148
    {
        ////(4148.) Total Character Score (EASY)
        public int CalculateScore(string word, string chars, int[] limits)
        {
            int[] freqCharWorld = new int[26];
            int score = 0;

            foreach (char currChar in word) 
            {
                freqCharWorld[currChar - 'a']++;
            }

            for(int index = 0; index < chars.Length; index++)
            {
                int freq = freqCharWorld[chars[index] - 'a'];
                score += Math.Min(limits[index], freq);
            }

            return score;
        }
    }
}

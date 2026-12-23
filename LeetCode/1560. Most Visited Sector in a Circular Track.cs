using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_1560
    {
        ////(1560.) Most Visited Sector in a Circular Track (EASY)
        public IList<int> MostVisited(int n, int[] rounds)
        {
            int[] freq = new int[101];
            int maxFreq = 0;

            freq[rounds[0]]++;

            for (int indexRounds = 1; indexRounds < rounds.Length; indexRounds++)
            {
                int start = rounds[indexRounds - 1];
                int end = rounds[indexRounds];

                if (start < end)
                {
                    for (int i = start; i <= end; i++)
                    {
                        freq[i]++;
                    }
                }
                else
                {
                    for (int i = start; i <= n; i++)
                    {
                        freq[i]++;
                    }

                    for (int i = 1; i <= end; i++)
                    {
                        freq[i]++;
                    }
                }

                freq[start]--;
            }

            for(int sector = 1; sector <= n; sector++)
            {
                maxFreq = Math.Max(maxFreq, freq[sector]);
            }

            List<int> result = new List<int>();

            for (int sector = 1; sector <= n; sector++)
            {
                if (freq[sector] == maxFreq)
                    result.Add(sector);
            }

            return result;
        }
    }
}

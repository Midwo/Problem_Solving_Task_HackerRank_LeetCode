using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_1202
    {
        ////(1202.) Smallest String With Swaps (MEDIUM)
        public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs)
        {
            StringBuilder sbSmallestStringSwaps = new StringBuilder();
            int[] groupS = new int[s.Length];
            Dictionary<int, int[]> leaderAndCharsCount = new Dictionary<int, int[]>();

            for(int i = 1; i < s.Length; i++)
            {
                groupS[i] = i;
            }

            foreach (var pair in pairs)
            {
                int leaderLeft = FindLeader(pair[0]);
                int leaderRight = FindLeader(pair[1]);

                if(leaderLeft != leaderRight)
                {
                    groupS[leaderRight] = leaderLeft;
                }
            }

            int FindLeader(int currLeader)
            {
                while (groupS[currLeader] != currLeader)
                {
                    groupS[currLeader] = groupS[groupS[currLeader]];
                    currLeader = groupS[currLeader];
                }

                return currLeader;
            }

            for (int indexS = 0; indexS < s.Length; indexS++)
            { 
                int leader = FindLeader(indexS);

                if (leaderAndCharsCount.ContainsKey(leader))
                {
                    leaderAndCharsCount[leader][s[indexS] - 'a']++;
                }
                else
                {
                    leaderAndCharsCount.Add(leader, new int[26]);
                    leaderAndCharsCount[leader][s[indexS] - 'a'] = 1;
                }
            }

            for(int index = 0; index < s.Length; index++)
            {
                int mainGroup = FindLeader(index);

                for(int i = 0; i < 26; i++)
                {
                    if (leaderAndCharsCount[mainGroup][i] > 0)
                    {
                        leaderAndCharsCount[mainGroup][i]--;
                        sbSmallestStringSwaps.Append((char)('a'+ i));
                        break;
                    } 
                }
            }

            return sbSmallestStringSwaps.ToString();
        }
    }
}

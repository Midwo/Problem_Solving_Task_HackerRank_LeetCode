using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_1668
    {
        ////(1668.) Maximum Repeating Substring (EASY)
        public int MaxRepeating(string sequence, string word)
        {
            int maxCount = 0;
            char firstCharWord = word[0];
            char lastCharWord = word[word.Length - 1];

            for (int indexStart = 0; indexStart <= sequence.Length - word.Length; indexStart++)
            {
                int currCount = 0;
                int tempIndex = indexStart;

                while (tempIndex + word.Length <= sequence.Length)
                { 
                    if (sequence[tempIndex] == firstCharWord && sequence[tempIndex + word.Length-1] == lastCharWord)
                    {
                        bool status = true;
                        int indexWord = 0;
                        for (int i = tempIndex; i < tempIndex+word.Length; i++)
                        {
                            if (sequence[i] != word[indexWord++])
                            {
                                status = false;
                                break;
                            }
                        }
                        if (!status) break;
                        tempIndex += word.Length;
                        currCount++;
                    }
                    else
                    {
                        break;
                    }
                    maxCount = Math.Max(currCount, maxCount);
                }
            }
            
            return maxCount;
        }
    }
}

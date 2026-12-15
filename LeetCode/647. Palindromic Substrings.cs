using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_647
    {
        ////(647.) Palindromic Substrings (MEDIUM)
        public int CountSubstrings(string s)
        {
            int palindromeCount = s.Length;

            for (int startIndex = 0; startIndex < s.Length-1; startIndex++)
            {
                char firstChar = s[startIndex];
                bool allCharsToSame = true;

                for (int nextIndex = startIndex+1; nextIndex < s.Length; nextIndex++)
                {
                    if (firstChar == s[nextIndex])
                    {
                        bool correct = true;
                        if (!allCharsToSame)
                        {
                            for (int offset = 1; offset <= (nextIndex - startIndex) / 2; offset++)
                            {
                                if (s[startIndex + offset] != s[nextIndex - offset])
                                {
                                    correct = false;
                                    break;
                                }
                            }

                            if (correct)
                                palindromeCount++;
                        }
                        else
                            palindromeCount++;
                    }
                    else
                        allCharsToSame = false;
                }
            }

            return palindromeCount;
        }
    }
}

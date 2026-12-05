using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_3561
    {
        ////(3561.) Resulting String After Adjacent Removals (MEDIUM)
        public string ResultingString(string s)
        {
            Stack<char> stackChars = new Stack<char>();

            for (int index = 0; index < s.Length; index++)
            {
                char currChar = s[index];

                if (stackChars.Count == 0)
                {
                    stackChars.Push(currChar);
                }
                else
                {
                    char lastChar = stackChars.Peek();

                    if (lastChar + 1 == currChar || lastChar - 1 == currChar || lastChar == 'a' && currChar == 'z' || lastChar == 'z' && currChar == 'a')
                    {
                        stackChars.Pop();
                    }
                    else
                    {
                        stackChars.Push(currChar);
                    }
                }
            }

            char[] reverseStack  = new char[stackChars.Count];

            while (stackChars.Count > 0)
            {
                reverseStack[(stackChars.Count)-1] = stackChars.Pop();
            }

            return new string(reverseStack);
        }
    }
}

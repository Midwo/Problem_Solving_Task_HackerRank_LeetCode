using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_1910
    {
        ////(1910.) Remove All Occurrences of a Substring (MEDIUM)
        public string RemoveOccurrences(string s, string part)
        {
            StringBuilder stringBuilderResult = new StringBuilder(s);

            char firstCharPart = part[0];
            int lengthPart = part.Length;

            for (int i = 0; i <= stringBuilderResult.Length - lengthPart; i++)
            {
                if (stringBuilderResult[i] == firstCharPart)
                {
                    bool currStatusDetected = true;
                    int indexPart = 1;
                    for (int j = i + 1; j < lengthPart + i; j++)
                    {
                        if (stringBuilderResult[j] != part[indexPart++])
                        {
                            currStatusDetected = false;
                            break;
                        }
                    }

                    if (currStatusDetected)
                    {
                        //Console.WriteLine(stringBuilderResult.ToString());
                        stringBuilderResult.Remove(i, lengthPart);
                        //Console.WriteLine(stringBuilderResult.ToString());
                        if (i - lengthPart - 1 < 0)
                        {
                            i = -1;
                        }
                        else
                        {
                            i -= lengthPart;
                        }
                    }
                }
            }
            
            return stringBuilderResult.ToString();
        }
    }
}

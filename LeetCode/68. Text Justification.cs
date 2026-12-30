using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_68
    {
        ////(68.) Text Justification (HARD)
        public IList<string> FullJustify(string[] words, int maxWidth)
        {
            List<string> resultList = new List<string>();
            int countSpaceSeparator = 0;
            List<string> currWindowString = new List<string>();
            int currLength = 0;

            for (int indexWords = 0; indexWords < words.Length; indexWords++)
            {
                string currWord = words[indexWords];

                if(currLength + currWord.Length > maxWidth)
                {
                    currWindowString.RemoveAt(currWindowString.Count-1);
                    currLength--;
                    countSpaceSeparator--;
                    if (countSpaceSeparator > 0)
                    {
                        int howManySpacesAdd = maxWidth - currLength;
                        int howManyAddAllPositions = howManySpacesAdd / countSpaceSeparator;
                        int howManyPositionsExtraAdd = howManySpacesAdd % countSpaceSeparator;
                        int indexList = 1;

                        while (countSpaceSeparator > 0)
                        {
                            if (howManyAddAllPositions > 0 && howManyPositionsExtraAdd > 0)
                            {
                                currWindowString[indexList] += new string(' ', howManyAddAllPositions + 1);
                                howManyPositionsExtraAdd--;
                            }
                            else if (howManyAddAllPositions > 0)
                            {
                                currWindowString[indexList] += new string(' ', howManyAddAllPositions);
                            }
                            else if (howManyPositionsExtraAdd > 0)
                            {
                                currWindowString[indexList] += ' ';
                                howManyPositionsExtraAdd--;
                            }

                            countSpaceSeparator--;
                            indexList += 2;
                        }
                    }
                    else
                    {
                        int howManySpacesAdd = maxWidth - currLength;
                        currWindowString[0] += new string(' ', howManySpacesAdd);
                    }

                    resultList.Add(string.Join("", currWindowString));

                    currWindowString.Clear();
                    currLength = currWord.Length + 1;
                    currWindowString.Add(currWord);
                    currWindowString.Add(" ");
                    countSpaceSeparator = 1;
                }
                else
                {
                    countSpaceSeparator++;
                    currLength += currWord.Length + 1;
                    currWindowString.Add(currWord);
                    currWindowString.Add(" ");
                }
            }
            currLength--;
            currWindowString.RemoveAt(currWindowString.Count - 1);
            currWindowString[currWindowString.Count-1] += new string(' ', maxWidth - currLength);
            resultList.Add(string.Join("", currWindowString));

            return resultList;
        }
    }
}

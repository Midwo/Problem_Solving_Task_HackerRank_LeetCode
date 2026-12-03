using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_1072
    {
        ////(1072.) Flip Columns For Maximum Number of Equal Rows (MEDIUM)
        public int MaxEqualRowsAfterFlips(int[][] matrix)
        {
            int maxCountPattern = 1; 
            Dictionary<string, int> dictFreqPattern = new Dictionary<string, int>();
            int rows = matrix.Length;
            int cols = matrix[0].Length; 

            for (int row = 0; row < rows; row++)
            {
                StringBuilder currPattern = new StringBuilder();
                int countSimilarNumber = 1;
                int lastNumber = matrix[row][0];

                for (int col = 1; col < cols; col++)
                {
                    if (matrix[row][col] != lastNumber)
                    {
                        currPattern.Append(countSimilarNumber);
                        currPattern.Append('-');
                        countSimilarNumber = 1;
                        lastNumber = matrix[row][col];
                    }
                    else
                    {
                        countSimilarNumber++;
                    }
                }

                currPattern.Append(countSimilarNumber);
                
                string stringPattern = currPattern.ToString();
                
                if (dictFreqPattern.ContainsKey(stringPattern))
                {
                    dictFreqPattern[stringPattern]++;
                    maxCountPattern = Math.Max(dictFreqPattern[stringPattern], maxCountPattern);
                }
                else
                {
                    dictFreqPattern.Add(stringPattern, 1);
                }
            }

            return maxCountPattern;
        }
    }
}

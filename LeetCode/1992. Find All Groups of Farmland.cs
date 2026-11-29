using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_1992
    {
        ////(1992.) Find All Groups of Farmland (MEDIUM)
        public int[][] FindFarmland(int[][] land)
        {
            List<int[]> resultGroups = new List<int[]>();
            int lastRow = 0;
            int lastCol = 0;
            int rows = land.Length;
            int cols = land[0].Length;

            for (int indexRow = 0; indexRow < rows; indexRow++)
            {
                for (int indexCol = 0; indexCol < cols; indexCol++)
                {
                    if (land[indexRow][indexCol] == 1)
                    {
                        lastRow = indexRow;
                        lastCol = indexCol;
                        SearchLandInGroup(indexRow, indexCol);
                        int[] currR1C1R2C2 = new int[4] { indexRow, indexCol, lastRow, lastCol };
                        resultGroups.Add(currR1C1R2C2);
                    }
                }
            }

            void SearchLandInGroup(int row, int col)
            {
                if(land[row][col] != 1)
                {
                    return;
                }
                else
                {
                    land[row][col] = -1;
                    if(row > lastRow)
                        lastRow = row;
                    if(col > lastCol)
                        lastCol = col;

                    if (row+1 < rows)
                        SearchLandInGroup(row+1, col);
                    if (col+1 < cols)
                        SearchLandInGroup(row, col+1);
                }
            }

            return resultGroups.ToArray();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_2088
    {
        ////(2088.) Count Fertile Pyramids in a Land (MEDIUM)
        public int CountPyramids(int[][] grid)
        {
            int rows = grid.Length;
            int cols = grid[0].Length;
            int countPiramids = 0;

            int[][] newGridContinueCount = new int[rows][];


            for (int row = 0; row < rows; row++)
            {
                int countContinueValue = 0;
                newGridContinueCount[row] = new int[cols];
                for (int col = 0; col < cols; col++)
                {
                    if (grid[row][col] == 1)
                    {
                        countContinueValue++;
                        newGridContinueCount[row][col] = countContinueValue;
                    }
                    else
                    {
                        countContinueValue = 0;
                    }
                }
            }

            for (int row = 0; row < rows; row++)
            {
                for(int col = 1; col < cols; col++)
                {
                    if (grid[row][col] == 1)
                    {
                        countPiramids += CountPyramids(row, col); 
                    }
                    if (grid[rows - 1 - row][cols-1-col] == 1)
                    {
                        countPiramids += CountReversePyramids(rows - 1 - row, cols - 1 - col);
                    }
                }
            }

            int CountPyramids(int row, int col)
            {
                int count = 0;
                int add = 1;
                
                for (int currRow = row+1; currRow < rows; currRow++)
                {
                    if (col+add < cols)
                    {
                        if (newGridContinueCount[currRow][col] >= add + 1 && newGridContinueCount[currRow][col + add] - newGridContinueCount[currRow][col] >= add)
                            count++;
                        else
                            break;
                    }
                    else
                    {
                        break;
                    }
                    add++;
                }

                return count;
            }

            int CountReversePyramids(int row, int col)
            {
                int count = 0;
                int add = 1;
                
                for(int currRow = row-1; currRow >= 0; currRow--)
                {
                    if(col - add >= 0 && col + add < cols)
                    {
                        if (newGridContinueCount[currRow][col] >= add+1 && newGridContinueCount[currRow][col+add] - newGridContinueCount[currRow][col] >= add)
                        {
                            count++;
                        }
                        else
                        {
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                    add++;
                }

                return count;
            }

            return countPiramids;
        }
    }
}

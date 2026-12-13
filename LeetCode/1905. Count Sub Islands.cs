using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_1905
    {
        ////(1905.) Count Sub Islands (MEDIUM)

        public int CountSubIslands(int[][] grid1, int[][] grid2)
        {
            int rows = grid2.Length;
            int cols = grid2[0].Length;
            int countIslands = 0;
            bool correct = true;

            bool[][] visited = new bool[rows][];

            for (int i = 0; i < rows; i++)
            {
                visited[i] = new bool[cols];
            }

            int[][] direction = [[0, 1], [1, 0], [0, -1], [-1, 0]];

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    correct = true;
                    if (visited[row][col] == false && grid2[row][col] == 1)
                    {
                        CheckGrid(row, col);
                        if (correct)
                            countIslands++;
                    }
                }
            }

            void CheckGrid(int row, int col)
            {
                if (!visited[row][col])
                {
                    visited[row][col] = true;

                    if (grid2[row][col] == 1)
                    {
                        if (grid1[row][col] == 0)
                            correct = false;
                        foreach (var currDirection in direction)
                        {
                            if (row + currDirection[0] >= 0 && row + currDirection[0] < rows && col + currDirection[1] >= 0 && col + currDirection[1] < cols)
                            {
                                CheckGrid(row + currDirection[0], col + currDirection[1]);
                            }
                        }
                    }
                }
            }

            return countIslands;
        }

    }
}

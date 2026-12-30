using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_4061
    {
        ////(4061.) Minimum Queen Moves to Reach Target (EASY)
        public int MinQueenMoves(int[] source, int[] target)
        {
            if (source[0] == target[0] && source[1] == target[1])
                return 0;
            else if (source[0] == target[0] || target[1] == source[1])
            {
                return 1;
            }

            if (Math.Abs(source[0] - target[0]) == Math.Abs(source[1] - target[1]))
            {
                return 1;
            }

            return 2;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_4153
    {
        ////(4153.) Maximum Reachable Level (EASY)
        public int MaxLevel(int x, int fastRate, int slowRate, int t)
        {
            if (x < 70)
            {
                int minLevelAdd = Math.Min(70 - x, t / fastRate);
                x += minLevelAdd;
                t -= fastRate * minLevelAdd;
            }

            return Math.Min(100, x + t / slowRate);
        }
    }
}

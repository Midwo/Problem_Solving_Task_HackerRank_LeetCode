using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_2437
    {
        ////(2437.) Number of Valid Clock Times (EASY)
        public int CountTime(string time)
        {
            int count = 0;

            if (time[3] == '?' && time[4] == '?')
                count = 60;
            else if (time[3] == '?')
                count = 6;
            else if (time[4] == '?')
                count = 10;

            if (time[0] == '?' && time[1] == '?')
            {
                if (count == 0)
                    count = 24;
                else
                    count *= 24;
            }
            else if (time[0] == '?')
            {
                if (time[1] >= '4')
                {
                    if (count == 0)
                        count = 2;
                    else
                        count *= 2;
                }
                else
                {
                    if (count == 0)
                        count = 3;
                    else
                        count *= 3;
                }
            }
            else if (time[1] == '?')
            {
                if (time[0] == '2')
                {
                    if (count == 0)
                        count = 4;
                    else
                        count *= 4;
                }
                else
                {
                    if (count == 0)
                        count = 10;
                    else
                        count *= 10;
                }
            }

            return count == 0? 1: count;
        }
    }
}

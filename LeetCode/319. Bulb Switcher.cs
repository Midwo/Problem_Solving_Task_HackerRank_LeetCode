using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_319
    {
        ////(319.) Bulb Switcher (MEDIUM)
        public int BulbSwitch(int n)
        {
            return (int)Math.Sqrt(n);

            ////1 1 1 1 1 1 1 1 1 1 - 1
            ////1 0 1 0 1 0 1 0 1 0 - 2           
            ////1 0 0 0 1 1 1 0 0 0 - 3           
            ////1 0 0 1 1 0 1 1 0 0 - 4           
            ////1 0 0 0 0 0 1 1 0 1 - 5           
            ////1 0 0 0 0 1 1 1 0 1 - 6         
            ////1 0 0 0 0 1 0 1 0 1 - 7          
            ////1 0 0 0 0 1 0 0 0 1 - 8
            ////1 0 0 0 0 1 0 0 1 1 - 9            
            ////1 0 0 0 0 1 0 0 1 0 - 10
            
            ////Sqrt(n)
        }
    }
}

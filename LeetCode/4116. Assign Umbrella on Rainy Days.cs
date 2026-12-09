using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_4116
    {
        ////(4116.) Assign Umbrella on Rainy Days (EASY)
        public string[] AssignUmbrella(int[] rain)
        {
            string[] result = new string[rain.Length];

            int countAlice = 0;
            int countBob = 0;

            for (int index = 0; index < rain.Length; index++)
            {
                if (rain[index] == 0)
                {
                    result[index] = "None";
                }
                else if(index+1 < rain.Length && rain[index+1] == 1 && countAlice <= countBob)
                {
                    countAlice++;
                    result[index] = "Alice";
                }
                else
                {
                    countBob++;
                    result[index] = "Bob";
                }
            }

            return result;
        }
    }
}

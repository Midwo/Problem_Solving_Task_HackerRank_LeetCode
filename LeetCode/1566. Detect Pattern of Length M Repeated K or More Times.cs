using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_1566
    {
        ////(1566.) Detect Pattern of Length M Repeated K or More Times (EASY)
        public bool ContainsPattern(int[] arr, int m, int k)
        {
            int length = arr.Length;
            
            for (int startIndex = 0; startIndex <= length-(m*k); startIndex++)
            {
                bool status = true;
                int inCorrectIndex = 0;

                for (int indexCheck = startIndex; indexCheck < startIndex+m; indexCheck++)
                {
                    int temp = arr[indexCheck];

                    for (int i = 1; i < k; i++)
                    {
                        if (temp != arr[indexCheck + (m * i)])
                        {
                            inCorrectIndex = indexCheck;
                            status = false;
                            break;
                        }
                    }

                    if (!status) break;
                }

                if (status) return true;
                startIndex = inCorrectIndex;
            } 

            return false;
        }
    }
}

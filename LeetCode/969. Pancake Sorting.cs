using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_969
    {
        ////(969.) Pancake Sorting (MEDIUM)
        public IList<int> PancakeSort(int[] arr)
        {
            IList<int> flipListReq = new List<int>();

            int length = arr.Length;

            for (int index = length-1; index > 0; index--)
            {
                int currMax = int.MinValue;
                int currMaxIndex = 0;

                for (int i = 0; i <= index; i++)
                {
                    if(currMax < arr[i])
                    {
                        currMax = arr[i];
                        currMaxIndex = i;
                    }
                }

                if (index == currMaxIndex)
                    continue;

                for (int i = 0; i <= currMaxIndex /2; i++) 
                { 
                    int temp = arr[i];
                    arr[i] = arr[currMaxIndex-i];
                    arr[currMaxIndex-i] = temp;
                }

                for (int i = 0; i <= index/2; i++)
                {
                    int temp = arr[i];
                    arr[i] = arr[index - i];
                    arr[index - i] = temp;
                }
                flipListReq.Add(currMaxIndex + 1);
                flipListReq.Add(index + 1);
            }
            
            return flipListReq;
        }
    }
}

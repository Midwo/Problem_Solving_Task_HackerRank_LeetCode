using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_3964
    {
        ////(3964.) Minimum Lights to Illuminate a Road (MEDIUM)
        public int MinLights(int[] lights)
        {
            List<int[]> lightInterval = new List<int[]>();

            for (int index = 0; index < lights.Length; index++)
            {
                if (lights[index] > 0)
                {
                    int temp = lights[index];
                    int[] newRange = new int[2] { index - temp, index + temp };
                    lightInterval.Add(newRange);
                }
            }

            lightInterval = lightInterval.OrderBy(x => x[0]).ToList();

            int sumLight = 0;

            if (lightInterval.Count == 0)
            {
                sumLight = lights.Length / 3;

                if (lights.Length % 3 > 0)
                {
                    sumLight++;
                }

                return sumLight;
            }

            if (lightInterval[0][0] > 0)
            {
                int missingCount = lightInterval[0][0];
                sumLight = missingCount / 3;

                if (missingCount % 3 > 0)
                {
                    sumLight++;
                }
            }

            int coveredUntil = lightInterval[0][1];

            for (int index = 1; index < lightInterval.Count; index++)
            {
                if (lightInterval[index][0] > coveredUntil + 1)
                {
                    int missingCount = lightInterval[index][0] - coveredUntil - 1;
                    sumLight += missingCount / 3;

                    if (missingCount % 3 > 0)
                    {
                        sumLight++;
                    }
                }

                if (lightInterval[index][1] > coveredUntil)
                {
                    coveredUntil = lightInterval[index][1];
                }
            }

            if (coveredUntil < lights.Length - 1)
            {
                int missingCount = (lights.Length - 1) - coveredUntil;
                sumLight += missingCount / 3;

                if (missingCount % 3 > 0)
                {
                    sumLight++;
                }
            }

            return sumLight;
        }
    }
}

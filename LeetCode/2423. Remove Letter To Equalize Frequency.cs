using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_2423
    {
        ////(2423.) Remove Letter To Equalize Frequency (EASY)
        public bool EqualFrequency(string word)
        {
            int[] freqChar = new int[26];

            foreach (char ch in word) 
            {
                freqChar[ch - 'a']++;
            }

            Dictionary<int, int> dictFreqCount = new Dictionary<int, int>();

            for (int i = 0; i < freqChar.Length; i++)
            {
                if (freqChar[i] > 0)
                {
                    if (dictFreqCount.ContainsKey(freqChar[i]))
                    {
                        dictFreqCount[freqChar[i]]++;
                    }
                    else
                    {
                        dictFreqCount.Add(freqChar[i], 1);
                    }
                }
            }

            if (dictFreqCount.Count > 2)
            {
                return false;
            } 
            else if(dictFreqCount.Count == 1)
            {
                foreach (var item in dictFreqCount)
                {
                    if (item.Key >= 2 && item.Key == 2 && item.Value >= 2)
                    {
                        return false;
                    }
                    if (item.Value == 1)
                    {
                        return true;
                    }
                    if (item.Key == 1)
                    {
                        return true;
                    }
                }

                return false;
            }

            int firstFreq = 0;
            int firstFreqCount = 0;
            bool secondFreq = false;

            foreach (var item in dictFreqCount)
            {
                if (secondFreq)
                {
                    if (firstFreqCount == 1 && firstFreq == 1 || item.Key == 1 && item.Value == 1)
                    {
                        return true;
                    }
                    else if (firstFreqCount == 1 && firstFreq - 1 == item.Key || item.Value == 1 && item.Key - 1 == firstFreq)
                    {
                        return true;
                    }                 
                }

                secondFreq = true;
                firstFreq = item.Key;
                firstFreqCount = item.Value;
            }

            return false;
        }
    }
}


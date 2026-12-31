using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_3813
    {
        ////(3813.) Vowel-Consonant Score (EASY)
        public int VowelConsonantScore(string s)
        {
            int countVowels = 0;
            int countConssonants = 0;
            //char[] vowels = ['a','e','i','o','u'];

            foreach (char currChar in s)
            {
                if ((currChar < 'a' || currChar > 'z'))
                    continue;
                else if(currChar == 'a' || currChar == 'e' || currChar == 'i' || currChar == 'o' || currChar == 'u')
                    ++countVowels;
                else 
                    ++countConssonants;
            }

            return countConssonants == 0? 0: countVowels / countConssonants;
        }
    }
}

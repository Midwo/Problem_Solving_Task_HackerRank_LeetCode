using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_895
    {
        ////(895.) Maximum Frequency Stack (HARD)
        public class FreqStack
        {

            private int _maxFreq;
            private Dictionary<int, int> _freqValue;
            private Dictionary<int, Stack<int>> _dataMap;
            public FreqStack()
            {
                _maxFreq = 0;
                _freqValue = new Dictionary<int, int>();
                _dataMap = new Dictionary<int, Stack<int>>();
            }

            public void Push(int val)
            {
                if (_freqValue.ContainsKey(val))
                {
                    _freqValue[val]++;
                }
                else
                {
                    _freqValue.Add(val, 1);
                }

                int freq = _freqValue[val];

                if (!_dataMap.ContainsKey(freq))
                {
                    _dataMap.Add(freq, new Stack<int>());
                }
                _maxFreq = _maxFreq < freq ? freq : _maxFreq;
                _dataMap[freq].Push(val);
            }

            public int Pop()
            {
                int returnLastMaxFreqValue = _dataMap[_maxFreq].Pop();

                if (_dataMap[_maxFreq].Count == 0)
                {
                    _dataMap.Remove(_maxFreq);
                    _maxFreq--;
                }
                _freqValue[returnLastMaxFreqValue]--;

                if (_freqValue[returnLastMaxFreqValue] == 0)
                {
                    _freqValue.Remove(returnLastMaxFreqValue);
                }
                return returnLastMaxFreqValue;
            }
        }
    }
}

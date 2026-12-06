using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_732
    {
        ////(732.) My Calendar III (HARD)       
        public class MyCalendarThree
        {
            private SortedDictionary<int, int> _sortedDicDiffValue;
            private int _maxCount;
            public MyCalendarThree()
            {
                _sortedDicDiffValue = new SortedDictionary<int, int>();
                _maxCount = 0;
            }

            public int Book(int startTime, int endTime)
            {
                if (_sortedDicDiffValue.ContainsKey(endTime))
                    _sortedDicDiffValue[endTime]--;
                else
                {
                    _sortedDicDiffValue.Add(endTime, -1);
                }
                
                if(_sortedDicDiffValue.ContainsKey(startTime))
                    _sortedDicDiffValue[startTime]++;
                else
                {
                    _sortedDicDiffValue.Add(startTime, 1);
                }

                int currCount = 0;

                foreach (var item in _sortedDicDiffValue)
                {
                    if (item.Key > endTime)
                        break;

                    currCount += item.Value;
                    
                    if (item.Key >= startTime)
                    {
                        _maxCount = Math.Max(_maxCount, currCount);
                    }
                }

                return _maxCount;
            }
        }
    }
}

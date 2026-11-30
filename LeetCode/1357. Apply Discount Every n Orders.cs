using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolving.LeetCode
{
    internal class LeetCode_1357
    {
        ////(1357.) Apply Discount Every n Orders (MEDIUM)
        public class Cashier
        {
            private int _numberClient;
            private int _discount;
            private Dictionary<int, int> _productsPrices;
            private int _freqClient;
            public Cashier(int n, int discount, int[] products, int[] prices)
            {
                _discount = discount;
                _numberClient = 0;
                _freqClient = n;

                _productsPrices = new Dictionary<int, int>();
                for (int i = 0; i < products.Length; i++)
                {
                    _productsPrices.Add(products[i], prices[i]);
                }
            }

            public double GetBill(int[] product, int[] amount)
            {
                double bill = 0;
                _numberClient++;

                for (int index = 0; index < product.Length; index++)
                {
                    bill += amount[index] * _productsPrices[product[index]];
                }

                if (_numberClient == _freqClient)
                {
                    bill = (bill * (100 - _discount)) / 100;
                    _numberClient = 0;
                }
                return bill;
            }
        }
    }
}

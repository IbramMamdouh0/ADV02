using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ACV02
{
    public class intersection
    {
        public static List<int> find(int[] a, int[] b)
        {
            Dictionary<int, int> freq = new Dictionary<int, int>();
            List<int> result = new List<int>();

            foreach (int num in a)
            {
                if (!freq.ContainsKey(num)) freq[num] = 0;
                freq[num]++;
            }

            foreach (int num in b)
            {
                if (freq.ContainsKey(num) && freq[num] > 0)
                {
                    result.Add(num);
                    freq[num]--;
                }
            }

            return result;
        }
    }

}

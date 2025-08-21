using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ACV02
{
    public class subarray
    {
        public static List<int> find(List<int> arr, int target)
        {
            int n = arr.Count;
            for (int i = 0; i < n; i++)
            {
                int sum = 0;
                List<int> temp = new List<int>();
                for (int j = i; j < n; j++)
                {
                    sum += arr[j];
                    temp.Add(arr[j]);
                    if (sum == target) return temp;
                }
            }
            return new List<int>();
        }
    }

}

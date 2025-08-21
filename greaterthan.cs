using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ACV02
{
    public class greaterthan
    {
        public static void queries(int[] arr, int[] q)
        {
            foreach (int x in q)
            {
                int count = 0;
                foreach (int num in arr)
                    if (num > x) count++;
                Console.WriteLine(count);
            }
        }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ACV02
{
    public class searchstack
    {
        public static void search(Stack<int> stack, int target)
        {
            int count = 0;
            foreach (int item in stack)
            {
                count++;
                if (item == target)
                {
                    Console.WriteLine($"Target was found successfully and the count = {count}");
                    return;
                }
            }
            Console.WriteLine("Target was not found");
        }
    }

}

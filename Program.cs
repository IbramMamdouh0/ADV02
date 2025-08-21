using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ACV02
{
    public class Program
    {
        static void Main()
        {
            int[] arr = { 5, 1, 4, 2, 8 };
            bubblesort.sort(arr);
            Console.WriteLine("BubbleSort: " + string.Join(", ", arr));

            var list = new List<int> { 1, 2, 3, 4, 5 };
            reversearraylist.reverse(list);
            Console.WriteLine("Reversed List: " + string.Join(", ", list));

            Console.WriteLine(balanced.isbalanced("[()]{ }") ? "Balanced" : "Not Balanced");
        }
    }
}

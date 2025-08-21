using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ACV02
{
    public class reversearraylist
    {
        public static void reverse(List<int> list)
        {
            int left = 0, right = list.Count - 1;
            while (left < right)
            {
                int temp = list[left];
                list[left] = list[right];
                list[right] = temp;
                left++;
                right--;
            }
        }
    }

}

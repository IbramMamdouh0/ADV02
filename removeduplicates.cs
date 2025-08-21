using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ACV02
{
    public class removeduplicates
    {
        public static int[] remove(int[] arr)
        {
            return arr.Distinct().ToArray();
        }
    }

}

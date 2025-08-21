using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ACV02
{
    public class removeodds
    {
        public static void remove(List<int> list)
        {
            list.RemoveAll(x => x % 2 != 0);
        }
    }

}

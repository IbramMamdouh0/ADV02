using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ACV02
{
    public class reversequeue
    {
        public static void reverse(Queue<int> q)
        {
            Stack<int> s = new Stack<int>();
            while (q.Count > 0) s.Push(q.Dequeue());
            while (s.Count > 0) q.Enqueue(s.Pop());
        }
    }

}

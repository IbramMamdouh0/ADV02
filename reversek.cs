using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ACV02
{
    public class reversek
    {
        public static void reverse(Queue<int> q, int k)
        {
            if (k > q.Count) return;

            Stack<int> s = new Stack<int>();
            for (int i = 0; i < k; i++) s.Push(q.Dequeue());
            while (s.Count > 0) q.Enqueue(s.Pop());
            int size = q.Count;
            for (int i = 0; i < size - k; i++) q.Enqueue(q.Dequeue());
        }
    }

}

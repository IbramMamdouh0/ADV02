using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ACV02
{
    public class myqueue
    {
        private Queue<object> q = new Queue<object>();

        public void enqueue(object item)
        {
            q.Enqueue(item);
        }

        public object dequeue()
        {
            return q.Dequeue();
        }

        public void print()
        {
            foreach (var item in q) Console.WriteLine(item);
        }
    }

}

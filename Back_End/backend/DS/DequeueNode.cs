using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.DS
{
    public class DequeueNode<T>
    {
        public T Data;
        public DequeueNode<T> Next;
        public DequeueNode<T> Prev;

        public DequeueNode(T data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }
    }
}

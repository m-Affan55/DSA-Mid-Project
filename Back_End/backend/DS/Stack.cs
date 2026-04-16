using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.DS
{
    public class Stack<T>
    {
        private Node<T> top;  
        private int count;

        public int Count => count; 


        public bool IsEmpty => top == null;

        
        public void Push(T data)
        {
            Node<T> newNode = new Node<T>(data);
            newNode.Next = top;  
            top = newNode;       
            count++;
        }

        
        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty");

            T data = top.Data;   
            top = top.Next;      
            count--;
            return data;
        }

        
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty");

            return top.Data;
        }

        
        public void Display()
        {
            if (IsEmpty)
            {
                Console.WriteLine("Stack is empty");
                return;
            }

            Console.Write("Top -> ");
            Node<T> current = top;
            while (current != null)
            {
                Console.Write(current.Data + " -> ");
                current = current.Next;
            }
            Console.WriteLine("NULL");
        }


        public void Clear()
        {
            top = null;
            count = 0;
        }
    }
}

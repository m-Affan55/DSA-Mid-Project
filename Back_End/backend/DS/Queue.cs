using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.DS
{
    public class Queue<T>
    {
        private Node<T> front;  
        private Node<T> rear;     
        private int count;

        public int Count => count;
        public bool IsEmpty => front == null;


        public void Enqueue(T data)
        {
            Node<T> newNode = new Node<T>(data);

            if (IsEmpty)
            {
                
                front = newNode;
                rear = newNode;
            }
            else
            {
                
                rear.Next = newNode;
                rear = newNode;
            }
            count++;
        }

        
        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty");

            T data = front.Data;  
            front = front.Next;   
            count--;

            
            if (front == null)
                rear = null;

            return data;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty");

            return front.Data;
        }

        // (for debugging)
        public void Display()
        {
            if (IsEmpty)
            {
                Console.WriteLine("Queue is empty");
                return;
            }

            Console.Write("Front -> ");
            Node<T> current = front;
            while (current != null)
            {
                Console.Write(current.Data);
                if (current.Next != null)
                    Console.Write(" -> ");
                current = current.Next;
            }
            Console.WriteLine(" <- Rear");
        }

        // Clear queue
        public void Clear()
        {
            front = null;
            rear = null;
            count = 0;
        }

        
        public bool Contains(T data)
        {
            Node<T> current = front;
            while (current != null)
            {
                if (current.Data.Equals(data))
                    return true;
                current = current.Next;
            }
            return false;
        }
    }
}

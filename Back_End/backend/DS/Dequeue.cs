using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.DS
{
    public class Dequeue<T>
    {
        private DequeueNode<T> head;    
        private DequeueNode<T> tail;    
        public int Count { get; private set; }

        public Dequeue()
        {
            head = null;
            tail = null;
            Count = 0;
        }

        public bool IsEmpty()
        {
            return Count == 0;
        }

        public void Clear()
        {
            head = null;
            tail = null;
            Count = 0;
        }
       
        public void AddFront(T item)
        {
            DequeueNode<T> node = new DequeueNode<T>(item);

            if (IsEmpty())
            {
                head = tail = node;
            }
            else
            {
                node.Next = head;
                head.Prev = node;
                head = node;
            }

            Count++;
        }

        public void AddBack(T item)
        {
            DequeueNode<T> node = new DequeueNode<T>(item);

            if (IsEmpty())
            {
                head = tail = node;
            }
            else
            {
                tail.Next = node;
                node.Prev = tail;
                tail = node;
            }

            Count++;
        }

       
        public T RemoveFront()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Deque is empty.");

            T value = head.Data;

            if (head == tail) 
            {
                head = tail = null;
            }
            else
            {
                head = head.Next;
                head.Prev = null;
            }

            Count--;
            return value;
        }

        public T RemoveBack()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Deque is empty.");

            T value = tail.Data;

            if (head == tail) 
            {
                head = tail = null;
            }
            else
            {
                tail = tail.Prev;
                tail.Next = null;
            }

            Count--;
            return value;
        }

        public T PeekFront()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Deque is empty.");

            return head.Data;
        }

        public T PeekBack()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Deque is empty.");

            return tail.Data;
        }
    }
}

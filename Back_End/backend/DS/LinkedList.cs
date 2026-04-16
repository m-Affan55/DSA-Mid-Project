using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.DS
{
    public class LinkedList<T>
    {
        public Node<T> head;
        private int count;

        public int Count => count;
        public bool IsEmpty => head == null;

        // Add at beginning
        public void AddFirst(T data)
        {
            Node<T> newNode = new Node<T>(data);
            newNode.Next = head;  
            head = newNode;
            count++;
        }

        // Add at end
        public void AddLast(T data)
        {
            Node<T> newNode = new Node<T>(data);

            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node<T> current = head;
                while (current.Next != null)  
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            count++;
        }


        public bool RemoveFirst()
        {
            if (head == null) return false;

            head = head.Next;  
            count--;
            return true;
        }

        
        public bool Remove(T data)  
        {
            if (head == null) return false;

            
            if (head.Data.Equals(data))  
            {
                head = head.Next;
                count--;
                return true;
            }

            
            Node<T> current = head;
            while (current.Next != null)
            {
                if (current.Next.Data.Equals(data))  
                {
                    current.Next = current.Next.Next;
                    count--;
                    return true;
                }
                current = current.Next;
            }

            return false;
        }

        
        public bool Contains(T data)  
        {
            Node<T> current = head;
            while (current != null)
            {
                if (current.Data.Equals(data))  
                    return true;
                current = current.Next;  
            }
            return false;
        }

        // Print all nodes
        public void Display()
        {
            Node<T> current = head;
            while (current != null)
            {
                Console.Write(current.Data + " -> ");
                current = current.Next;  
            }
            Console.WriteLine("NULL");
        }

        public T GetAt(int index)  
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException();

            Node<T> current = head;
            for (int i = 0; i < index; i++)
            {
                current = current.Next;  
            }
            return current.Data;
        }

        
        public Node<T> GetLast()
        {
            if (head == null)
                return null;

            Node<T> current = head;
            while (current.Next != null)
            {
                current = current.Next;
            }
            return current;
        }

        
        public void Clear()
        {
            head = null;
            count = 0;
        }
    }
}

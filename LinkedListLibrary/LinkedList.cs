using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedListLibrary
{
    public class LinkedList
    {
        private Node _head;
        private int _count;

        public Node Head => _head;
        public int Count => _count;

        public LinkedList()
        {
            _head = null;
            _count = 0;
        }

        // Adds a new node with the given value to the beginning of the list
        public void AddFirst(string value)
        {
            Node newNode = new Node(value);

            if (_head == null)
            {
                _head = newNode;
            }
            else
            {
                newNode.Next = _head;
                _head = newNode;
            }

            _count++;
        }

        // Adds a new node with the given value to the end of the list
        public void AddLast(string value)
        {
            Node newNode = new Node(value);

            if (_head == null)
            {
                _head = newNode;
            }
            else
            {
                Node current = _head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }

            _count++;
        }

        // Removes the first node in the list
        public void RemoveFirst()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("The list is empty");
            }

            _head = _head.Next;
            _count--;
        }

        // Removes the last node in the list
        public void RemoveLast()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("The list is empty");
            }

            if (_head.Next == null)
            {
                _head = null;
            }
            else
            {
                Node current = _head;
                while (current.Next.Next != null)
                {
                    current = current.Next;
                }
                current.Next = null;
            }

            _count--;
        }

        // Retrieves the value of the node at the given index
        public string GetValue(int index)
        {
            if (_head == null)
            {
                throw new InvalidOperationException("The list is empty");
            }

            if (index < 0 || index >= _count)
            {
                throw new IndexOutOfRangeException("Index is out of range");
            }

            Node current = _head;
            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }

            return current.Value;
        }
    }

}

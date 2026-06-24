using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_12._1
{
    public class Node
    {
        public int Value;
        public Node next;
        public Node (int value)
        {
            Value = value;
            next = null;
        }
    }
    class LinkedList
    {
        private Node head;
        private Node tail;
        private int size;
        public int Size { get { return size; } }
        public LinkedList()
        {
            this.head = null;
            this.tail = null;
            this.size = 0;
        }
        public bool IsEmpty()
        {
            return this.size == 0; //if size is 0, the list is empty
        }
        public void AddFirst(int val)
        {
            Node newNode = new Node(val); //create a new node with the given value
            if (IsEmpty())
            {
                head = tail = newNode; //if the list is empty, the new node becomes both head and tail
            }
            else
            {
                newNode.next = head; //point the new node's next to the current head
                head = newNode; //update the head to be the new node
            }
            size++; //increment the size of the list
        }
        public void AddLast(int val)
        {
            Node newNode = new Node(val);
            if (IsEmpty()) //checks if list is empty
            {
                head = tail = newNode; //points the head and tail to the new node
            }
            else
            {
                tail.next = newNode; //points the current tail's next to the new node
                tail = newNode; //update the tail to be the new node
            }
            size++; //increment the size of the list
        }
    }
}

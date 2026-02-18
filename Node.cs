using System;
using System.Collections.Generic;
using System.Text;

namespace Mod5StackLL
{
    internal class Node
    {// we could make this of any type. But were keeping it simple here
        public int data;
        public Node next;
        public Node(int value)
        {
            this.data = value;
            this.next = null;
        }
    }

    internal class StackLL
    {
        // by default set to private
        Node top; // head of the LinkedList
        int size;
        //In constrast to our array implementation, there is no need to pass a size
        // because the array is dynamic
        public StackLL()
        {
            this.top = null;
            this.size = 0;
        }
        public bool IsEmpty()
        {
            return this.size == 0;
        }
        //Like AddFirst with O(1)
        public void Push(int val)
        {
            Node newNode = new Node(val);
            if(IsEmpty())
            this.top = newNode;
            else
            {
                newNode.next = this.top;
                this.top = newNode;
            }
            size++;
        }
        //O(1)
        public int Pop()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Stack is empty!");

            int value = this.top.data;
            this.top = this.top.next;
            size--;
            return value;
        }
        //O(1)
        public int Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Stack is empty");
            return top.data;
        }

        //O(n)
        public void Display()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Stack is empty");
                return;
            }
            Node temp = top;

            while(temp != null)
            {
                Console.WriteLine(temp.data);
                temp = temp.next;
            }
        }
    }
}

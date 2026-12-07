using System;
using System.Text;

namespace Binary_Search_Tree
{
    class Node
    {
        private int _data;
        private Node _left;
        private Node _right;

        public Node(int value)
        {
            _data = value;
            _left = null;
            _right = null;
        }

        public int Data
        {
            get { return _data; }
            set { _data = value; }
        }

        public Node Left
        {
            get { return _left; }
            set { _left = value; }
        }

        public Node Right
        {
            get { return _right; }
            set { _right = value; }
        }
    }


    class BinarySearchTree
    {
        private Node _root;
        private int _count;

        public BinarySearchTree()
        {
            _root = null;
            _count = 0;
        }

        public void addLeaf(int value)
        {

            if (_count == 0)
            {
                Node current = new Node(value);
                _root = current;
            }
            else
            {
                insertLeaf(_root, value);
            }
            _count++;
        }

        private void insertLeaf(Node current, int value)
        {

            if (value < current.Data)
            {
                if (current.Left == null)
                {
                    current.Left = new Node(value);
                }
                else
                {
                    insertLeaf(current.Left, value);
                }
            }
            if (value > current.Data)
            {
                if (current.Right == null)
                {
                    current.Right = new Node(value);
                }
                else
                {
                    insertLeaf(current.Right, value);
                }
            }
        }

        public void printTreeOrder()
        {
            if (_count == 0)
            {
                Console.WriteLine("Empty Tree");
            }
            else
            {
                printLeaf(_root);
            }
        }

        private void printLeaf(Node current)
        {
            if (current.Right != null)
            {
                printLeaf(current.Left);
            }

            Console.WriteLine(current.Data);

            if (current.Left != null)
            {
                printLeaf(current.Right);
            }
        }



        public bool doesExist(int value)
        {
            if (count == 0) return false;

            return (doesValueExist(_root, value));
        }

        private bool doesValueExist(Node current, int value)
        {
            bool rv = false;

            if (current.Data == value)
            {
                rv = true;
            }
            else if ((value < current.Data) && (current.Left != null))
            {
                rv = doesValueExist(current.Left, value);
            }
            else
            {
                rv = doesValueExist(current.Right, value);
            }

            return rv;
        }

    }


    class Program
    {
        static void Main(string[] args)
        {
            BinarySearchTree tree = new BinarySearchTree();

            while (true)
            {
                Console.Write("Input next data element (-1 to exit): ");
                int intTemp = Convert.ToInt32(Console.ReadLine());
                if (intTemp < 0) break;
                tree.addLeaf(intTemp);
                Console.WriteLine("Tree in Order");
                tree.printTreeOrder();
            }
            Console.WriteLine("Tree by Level");
            tree.printTreeLevel();

            while (true)
            {
                Console.Write("Input data element to search for (-1 to exit): ");
                int intTemp = Convert.ToInt32(Console.ReadLine());
                if (intTemp < 0) break;
                Console.WriteLine("{0} found? {1}", intTemp, tree.doesExist(intTemp));
            }

            Console.WriteLine("Hit 'Enter' to exit");
            Console.ReadLine();
        }
    }
}﻿


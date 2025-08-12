using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    public class ObjectList
    {
        public void Add(object item)
        {
            throw new NotImplementedException();
        }
        public int this[int index]
        {
            get
            {
                throw new NotImplementedException();
            }
        }
    }

    public class List
    {
        public void Add(int item)
        {
            throw new NotImplementedException();
        }
        public int this[int index]
        {
            get
            {
                throw new NotImplementedException();
            }
        }
    }

    public class  Product
    {
        public int ProductName{ get; set; }
        public decimal Price { get; set; }
    }
    public class  Book : Product
    {
        public string ISBN { get; set; }
    }
    public class BookList
    {
        public void Add(Book item)
        {
            throw new NotImplementedException();
        }
        public int this[int index]
        {
            get
            {
                throw new NotImplementedException();
            }
        }
    }
    public class IntArray
    {
        private int[] items;
        private int count;
        public IntArray(int capacity)
        {
            items = new int[capacity];
            count = 0;
        }
        public void Add(int item)
        {
            if (count >= items.Length)
            {
                throw new InvalidOperationException("Array is full");
            }
            items[count++] = item;
            //items[count] = item;
            //count++;
        }
        public bool Remove(int item)
        {
            int index = -1;
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] == item)
                {
                    items[i] = 0;
                    return true;
                }
            }
            return false;
        }

        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                {
                    throw new IndexOutOfRangeException("Index out of bounds");
                }
                return items[index];
            }
            set
            {
                if (index < 0 || index >= count)
                {
                    throw new IndexOutOfRangeException("Index out of bounds");
                }
                items[index] = value;
            }
        }
    }
}

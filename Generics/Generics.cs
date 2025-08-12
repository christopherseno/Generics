using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    //constraint
    public class GenericDictionary<TKey, TValue>
    {
        public void Add(TKey key, TValue value)
        {
            throw new NotImplementedException();
        }
        public void Remove(TKey key, TValue value)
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

    public class GenericList<T>
    {
        public void Add(T item)
        {
            throw new NotImplementedException();
        }
        public void Remove(T item) { 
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
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced04
{
    internal class MyList<T>
    {
        private T[] items;
        private int count;

        public MyList(int capacity = 10)
        {
            items = new T[capacity];
            count = 0;
        }

        public void Add(T item)
        {
            if (count == items.Length)
            {
                Array.Resize(ref items, items.Length * 2);
            }
            items[count++] = item;
        }

        public int Count => count;

        // --- Implement Required Methods ---
        public bool Exists(Predicate<T> match)
        {
            for (int i = 0; i < count; i++)
            {
                if (match(items[i]))
                    return true;
            }
            return false;
        }

        public T Find(Predicate<T> match)
        {
            for (int i = 0; i < count; i++)
            {
                if (match(items[i]))
                    return items[i];
            }
            return default;
        }

        public List<T> FindAll(Predicate<T> match)
        {
            List<T> result = new List<T>();
            for (int i = 0; i < count; i++)
            {
                if (match(items[i]))
                    result.Add(items[i]);
            }
            return result;
        }

        public int FindIndex(Predicate<T> match)
        {
            for (int i = 0; i < count; i++)
            {
                if (match(items[i]))
                    return i;
            }
            return -1;
        }

        public T FindLast(Predicate<T> match)
        {
            for (int i = count - 1; i >= 0; i--)
            {
                if (match(items[i]))
                    return items[i];
            }
            return default;
        }

        public int FindLastIndex(Predicate<T> match)
        {
            for (int i = count - 1; i >= 0; i--)
            {
                if (match(items[i]))
                    return i;
            }
            return -1;
        }

        public void ForEach(Action<T> action)
        {
            for (int i = 0; i < count; i++)
            {
                action(items[i]);
            }
        }

        public bool TrueForAll(Predicate<T> match)
        {
            for (int i = 0; i < count; i++)
            {
                if (!match(items[i]))
                    return false;
            }
            return true;
        }
    }
}

using MyRes.Enums;
using System.Collections;
using System.Collections.Generic;

namespace MyRes
{
    public class TableRequests : IEnumerable<IMenuItem>
    {
        private readonly Dictionary<string, List<IMenuItem>> requests
            = new Dictionary<string, List<IMenuItem>>();

        public void Add<T>(string customerName) where T : IMenuItem, new()
        {
            if (!requests.ContainsKey(customerName))
                requests[customerName] = new List<IMenuItem>();

            requests[customerName].Add(new T());
        }
        public void AddInstance(IMenuItem item, string customerName)
        {
            if (!requests.ContainsKey(customerName))
                requests[customerName] = new List<IMenuItem>();

            requests[customerName].Add(item);
        }
        public IEnumerable<T> Get<T>() where T : IMenuItem
        {
            foreach (var customer in requests.Values)
            {
                foreach (var item in customer)
                {
                    if (item is T typed)
                        yield return typed;
                }
            }
        }

        public IEnumerable<IMenuItem> this[string customerName]
        {
            get
            {
                if (requests.ContainsKey(customerName))
                    return requests[customerName];
                return new List<IMenuItem>();
            }
        }

        public IEnumerator<IMenuItem> GetEnumerator()
        {
            foreach (var kvp in requests)
            {
                foreach (var item in kvp.Value)
                    if (item is Drink) yield return item;

                foreach (var item in kvp.Value)
                    if (!(item is Drink)) yield return item;
            }
        }
        public Dictionary<string, List<IMenuItem>> GetRequests()
        {
            return requests;
        }

        public void Clear()
        {
            requests.Clear();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}

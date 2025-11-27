using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsWorkShop
{
	/*5.	implement a custom list called FixedSizeList<T> with a predetermined capacity. 
	 *      This list should not allow more elements than its capacity and 
	 */
	public class FixedSizeList<T> : IEnumerable<T>
	{
        public int Capacity { get; set; }
        public List<T> List { get; set; }

        public FixedSizeList(int capacity)
        {
            Capacity = capacity;
            List = new List<T>(capacity);
        }

        public void Add(T item)
        {
            if(List.Count >= Capacity) 
            {
                throw new Exception("List has reached the maximum capacity.");
            }
            List.Add(item);
        }

        public T Get(int index)
        {
            if(index <0 || index >= List.Count)
            {
                throw new Exception("Index out of range");
            }
            return List[index];
        }

        public IEnumerator<T> GetEnumerator()
        {
            return List.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return List.GetEnumerator();
        }
    }
}

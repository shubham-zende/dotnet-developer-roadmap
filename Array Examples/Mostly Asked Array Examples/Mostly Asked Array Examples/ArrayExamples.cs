using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mostly_Asked_Array_Examples
{
    public class ArrayExamples
    {
        public void ReverseArrayWithBuiltIn()
        {
            int[] n = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Array.Reverse(n);

            foreach (var i in n)
            {
                Console.Write(i + ",");
            }
        }

        public void ReverseArrayWithoutBuiltIn()
        {
            int[] n = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int length = n.Length - 1;
            string result = null;
            while(length >= 0)
            {
                result = result + n[length] + Environment.NewLine;
                length--;
            }
            Console.WriteLine($"reversed array is: {result}");

        }
        public void SortingArrayDescending()
        {
            int[] a = { 98, 435, 45, 4, 567, 8, 2, 8, 2, 5, 0, 87 };
            Array.Sort(a);
            Array.Reverse(a);
            foreach(int i in a)
            {
                Console.WriteLine(i);
            }
        }
        public void SortingArrayAscending()
        {
            int[] a = { 98, 32, 45, 6, 39, 23, 5, 3, 1, 90 };
            int temp;
            for(int i = 0; i < a.Length; i++)
            {
                for(int j = i + 1; j < a.Length; j++)
                {
                    if (a[i] > a[j])
                    {
                        temp = a[i];
                        a[i] = a[j];
                        a[j] = temp;
                    }
                }
            }
            foreach(int i in a)
            {
                Console.WriteLine(i);
            }
        }
    }
    
}

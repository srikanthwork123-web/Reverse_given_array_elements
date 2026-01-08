using System;//namespace =>namespace contains classes
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_given_array_elements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = { 1, 2, 3, 4, 5 };//size not declare here.we can also create the array 
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write(a[i] + " ");
            }
            Array.Reverse(a);//array is a predefined class in system namespace and array class having reverse method.
            //reverse will reverse the values of given array.
            Console.WriteLine(" ");
            Console.WriteLine("Reversed Array ");
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write(a[i] + " ");
            }
            Console.ReadLine();
        }
    }
}
/* output:
 1 2 3 4 5
Reversed Array
5 4 3 2 1
*/

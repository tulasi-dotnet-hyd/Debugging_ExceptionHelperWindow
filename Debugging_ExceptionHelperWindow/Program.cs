using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Debugging_ExceptionHelperWindow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 10, b = 0; 
            int result = a / b; 
            Console.WriteLine(result);
        }
    }
}

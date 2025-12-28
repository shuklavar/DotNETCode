using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dynamic_VARDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var data="Varunakar";
            Console.WriteLine(data);
            data = "20";
            Console.WriteLine(data);
            //data = 10;// can not convert int to string
            //Console.WriteLine(data);

            dynamic d = "Shukla";
            d = 10;
            Console.WriteLine(d);
            //
            dynamic d1 = "Jatindar";
            dynamic d2 = 10;
            var d3 = d1 + d2;
           
       
            Console.WriteLine(d3);

            dynamic a = 10;
            dynamic b = "20";
            dynamic result = a + b;
            Console.WriteLine(result);

            int a1 = 10;
            string a2 = "Varunakar";
            var a3 = a1 + a2;
            dynamic y = DateTime.Now;
            Console.WriteLine(a1+y);

            Console.ReadLine();
        }
    }
}

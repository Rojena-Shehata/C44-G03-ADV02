using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public class Reader
    {
        public static void Read<T>(Func<T> converter)
        {
            string? input=Console.ReadLine();
            //converter.Invoke(Converter.Read(input));

        }
    }
}

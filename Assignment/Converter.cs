using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public static class Converter<T>
    {
        public static bool convertTOInt( string input,out int output)
        {
            bool isParsed = int.TryParse(input, out output);
            return isParsed;
        }
    }
}

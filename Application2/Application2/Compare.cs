using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application2
{
    internal class Compare
    {
        public static bool AreEqual<T>(T first,T second) where T: class
        {
            return first == second;
        }
    }
}

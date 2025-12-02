using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application2
{
    internal interface ITask<TResults>
    {
        TResults Perform();
    }
}

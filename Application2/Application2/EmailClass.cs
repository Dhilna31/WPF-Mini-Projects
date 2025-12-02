using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application2
{
    internal class EmailClass : ITask<string>
    {

        public string Message { get; set; }
        public string Recipient { get; set; }
        public string Perform()
        {
            return $"Email sent to {Recipient} with message {Message}";
        }
    }
}

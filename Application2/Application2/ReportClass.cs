using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application2
{
    internal class ReportClass:ITask<string>
    {
        public string ReportName { get; set; }

        public string Perform()
        {
            return $"Email sent to {ReportName} generated successfully";
        }
    }
}

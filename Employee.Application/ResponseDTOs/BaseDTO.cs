using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.ResponseDTOs
{
    public class BaseDTO
    {
        public string RequestId { get; set; }
        public string ResponseMessage { get; set; }
    }
}

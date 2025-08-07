using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Domain.Entities
{
    public class GetEmployeeListRequest
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}

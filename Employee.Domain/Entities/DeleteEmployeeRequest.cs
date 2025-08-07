using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Domain.Entities
{
    public class DeleteEmployeeRequest
    {
        public Guid EmpId { get; set; }
    }
}

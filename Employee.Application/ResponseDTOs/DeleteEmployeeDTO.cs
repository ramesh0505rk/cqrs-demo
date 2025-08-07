using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.ResponseDTOs
{
    public class DeleteEmployeeDTO : BaseDTO
    {
        public Guid EmpId { get; set; }
    }
}

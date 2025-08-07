using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Domain.Entities
{
    public class GetEmployeeListResponse
    {
        public string Name { get; set; }
        public Guid EmpId { get; set; }
        public string Role { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
    }
}

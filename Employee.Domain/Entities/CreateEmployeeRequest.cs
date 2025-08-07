using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Domain.Entities
{
    public class CreateEmployeeRequest
    {
        public string Name { get; set; }
        public string Role { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
    }
}

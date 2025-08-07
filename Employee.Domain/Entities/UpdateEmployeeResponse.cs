using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Domain.Entities
{
    public class UpdateEmployeeResponse
    {
        [JsonProperty("empId")]
        public Guid EmpId { get; set; }
    }
}

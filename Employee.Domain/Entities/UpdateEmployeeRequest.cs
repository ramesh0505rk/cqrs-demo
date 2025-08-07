using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Employee.Domain.Entities
{
    public class UpdateEmployeeRequest
    {
        [JsonProperty("empId")]
        public Guid EmpId { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("role")]
        public string Role { get; set; }
        [JsonProperty("department")]
        public string Department { get; set; }
        [JsonProperty("email")]
        public string Email { get; set; }
    }
}

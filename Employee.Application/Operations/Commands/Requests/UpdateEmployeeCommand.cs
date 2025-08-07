using Employee.Application.ResponseDTOs;
using MediatR;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Operations.Commands.Requests
{
    public class UpdateEmployeeCommand : IRequest<UpdateEmployeeDTO>
    {
        [JsonIgnore]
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

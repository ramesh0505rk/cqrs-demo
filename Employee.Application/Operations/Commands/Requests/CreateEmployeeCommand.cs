using Employee.Application.ResponseDTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Operations.Commands.Requests
{
    public class CreateEmployeeCommand : IRequest<CreateEmployeeDTO>
    {
        public string Name { get; set; }
        public string Role { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
    }
}

using Employee.Application.ResponseDTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Operations.Commands.Requests
{
    public class DeleteEmployeeCommand : IRequest<DeleteEmployeeDTO>
    {
        public Guid EmpId { get; set; }
    }
}

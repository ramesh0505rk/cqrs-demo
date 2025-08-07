using Employee.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Infrastructure.Interfaces
{
    public interface IEmployeeCommandRepository
    {
        Task<CreateEmployeeResponse> CreateEmployee(CreateEmployeeRequest request, CancellationToken cancellationToken);
        Task<UpdateEmployeeResponse> UpdateEmployee(UpdateEmployeeRequest request, CancellationToken cancellationToken);
        Task<DeleteEmployeeResponse> DeleteEmployee(DeleteEmployeeRequest request, CancellationToken cancellationToken);
    }
}

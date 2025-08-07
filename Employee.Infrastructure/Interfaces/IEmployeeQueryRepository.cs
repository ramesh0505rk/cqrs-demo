using Employee.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Infrastructure.Interfaces
{
    public interface IEmployeeQueryRepository
    {
        Task<List<GetEmployeeListResponse>> GetEmployeeList(GetEmployeeListRequest request, CancellationToken cancellationToken);
    }
}

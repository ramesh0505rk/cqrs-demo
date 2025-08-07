using Employee.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Operations.Queries.Requests
{
    public class GetEmployeeListQuery : IRequest<List<GetEmployeeListResponse>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}

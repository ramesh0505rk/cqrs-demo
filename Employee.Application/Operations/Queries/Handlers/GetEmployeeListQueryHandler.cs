using AutoMapper;
using Employee.Application.Operations.Queries.Requests;
using Employee.Domain.Entities;
using Employee.Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Operations.Queries.Handlers
{
    public class GetEmployeeListQueryHandler : IRequestHandler<GetEmployeeListQuery, List<GetEmployeeListResponse>>
    {
        private readonly IEmployeeQueryRepository _employeeQueryRepository;
        private readonly ILogger<GetEmployeeListQueryHandler> _logger;
        private readonly IMapper _mapper;

        public GetEmployeeListQueryHandler(IEmployeeQueryRepository employeeCommandRepository, ILogger<GetEmployeeListQueryHandler> logger, IMapper mapper)
        {
            // Constructor logic if needed
            _employeeQueryRepository = employeeCommandRepository;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<List<GetEmployeeListResponse>> Handle(GetEmployeeListQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Information in GetEmployeeListQueryHandler: Input Parameters: {Request}", JsonConvert.SerializeObject(request));

            var req = _mapper.Map<GetEmployeeListRequest>(request);
            var result = await _employeeQueryRepository.GetEmployeeList(req, cancellationToken);
            return result;
        }
    }
}

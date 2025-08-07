using AutoMapper;
using Employee.Application.Operations.Commands.Requests;
using Employee.Application.ResponseDTOs;
using Employee.Domain.Entities;
using Employee.Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Operations.Commands.Handlers
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, CreateEmployeeDTO>
    {
        private readonly IEmployeeCommandRepository _employeeCommandRepository;
        private readonly ILogger<CreateEmployeeCommandHandler> _logger;
        private readonly IMapper _mapper;

        public CreateEmployeeCommandHandler(IEmployeeCommandRepository employeeCommandRepository, ILogger<CreateEmployeeCommandHandler> logger, IMapper mapper)
        {
            _employeeCommandRepository = employeeCommandRepository;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<CreateEmployeeDTO> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Information in CreateEmployeeCommandHandler: Input Parameters: {Request}", request);

            var req = _mapper.Map<CreateEmployeeRequest>(request);
            var result = await _employeeCommandRepository.CreateEmployee(req, cancellationToken);
            var response = CreateSuccessResponse(result);
            return response;
        }

        private static CreateEmployeeDTO CreateSuccessResponse(CreateEmployeeResponse response)
        {
            return new CreateEmployeeDTO
            {
                EmpId = response.EmpId,
                RequestId = Guid.NewGuid().ToString(),
                ResponseMessage = "Employee created successfully"
            };
        }
    }
}
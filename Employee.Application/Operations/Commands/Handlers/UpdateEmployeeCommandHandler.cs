using AutoMapper;
using Employee.Application.Operations.Commands.Requests;
using Employee.Application.ResponseDTOs;
using Employee.Domain.Entities;
using Employee.Infrastructure.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Operations.Commands.Handlers
{
    public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, UpdateEmployeeDTO>
    {
        private readonly IEmployeeCommandRepository _employeeCommandRepository;
        private readonly ILogger<UpdateEmployeeCommandHandler> _logger;
        private readonly IMapper _mapper;

        public UpdateEmployeeCommandHandler(IEmployeeCommandRepository employeeCommandRepository, ILogger<UpdateEmployeeCommandHandler> logger, IMapper mapper)
        {
            _employeeCommandRepository = employeeCommandRepository;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<UpdateEmployeeDTO> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Information in UpdateEmployeeCommandHandler: Input Parameters: {Request}", request);

            var req = _mapper.Map<UpdateEmployeeRequest>(request);
            var result = await _employeeCommandRepository.UpdateEmployee(req, cancellationToken);
            var response = CreateSuccessResponse(result);
            return response;
        }

        public static UpdateEmployeeDTO CreateSuccessResponse(UpdateEmployeeResponse response)
        {
            return new UpdateEmployeeDTO
            {
                EmpId = response.EmpId,
                RequestId = Guid.NewGuid().ToString(),
                ResponseMessage = "Employee updated successfully"
            };
        }
    }
}

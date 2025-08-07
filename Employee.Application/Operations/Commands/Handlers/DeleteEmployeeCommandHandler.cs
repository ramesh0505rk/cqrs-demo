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
    public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, DeleteEmployeeDTO>
    {
        private IEmployeeCommandRepository _employeeCommandRepository;
        private ILogger<DeleteEmployeeCommandHandler> _logger;
        private IMapper _mapper;

        public DeleteEmployeeCommandHandler(IEmployeeCommandRepository employeeCommandRepository, ILogger<DeleteEmployeeCommandHandler> logger, IMapper mapper)
        {
            _employeeCommandRepository = employeeCommandRepository;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<DeleteEmployeeDTO> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Information in DeleteEmployeeCommandHandler: Input Parameters: {Request}", request);

            var req = _mapper.Map<DeleteEmployeeRequest>(request);
            var result = await _employeeCommandRepository.DeleteEmployee(req, cancellationToken);
            var response = CreateSuccessResponse(result);
            return response;
        }

        public static DeleteEmployeeDTO CreateSuccessResponse(DeleteEmployeeResponse response)
        {
            return new DeleteEmployeeDTO
            {
                EmpId = response.EmpId,
                RequestId = Guid.NewGuid().ToString(),
                ResponseMessage = "Employee deleted successfully"
            };
        }
    }
}

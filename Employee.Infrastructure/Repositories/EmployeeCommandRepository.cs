using Dapper;
using Employee.Domain.Entities;
using Employee.Infrastructure.Interfaces;
using Employee.Infrastructure.Presistence;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Employee.Infrastructure.Repositories
{
    public class EmployeeCommandRepository : IEmployeeCommandRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        private readonly ILogger<EmployeeCommandRepository> _logger;

        public EmployeeCommandRepository(IDbConnectionFactory dbConnectionFactory, ILogger<EmployeeCommandRepository> logger)
        {
            _dbConnectionFactory = dbConnectionFactory;
            _logger = logger;
        }

        public async Task<CreateEmployeeResponse> CreateEmployee(CreateEmployeeRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Information in EmployeeCommandRepository.CreateEmployee: Input Parameters: {Request}", JsonConvert.SerializeObject(request));
                using var connection = await _dbConnectionFactory.GetOpenConnection(cancellationToken);

                var empId = Guid.NewGuid().ToString();

                var parameters = new DynamicParameters();
                parameters.Add("@Name", request.Name);
                parameters.Add("@EmpId", empId);
                parameters.Add("@Role", request.Role);
                parameters.Add("@Department", request.Department);
                parameters.Add("@Email", request.Email);

                var result = await connection.QuerySingleOrDefaultAsync<CreateEmployeeResponse>(
                    DBQueries.CreateEmployee,
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure);

                return result;
            }
            catch (Exception ex)
            {
                var inputParams = new { request };
                _logger.LogError(ex, "Error thrown in EmployeeCommandRepository.CreateEmployee. Input parameters: {InputParams}", JsonConvert.SerializeObject(inputParams));
                throw;
            }
        }

        public async Task<UpdateEmployeeResponse> UpdateEmployee(UpdateEmployeeRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Information in EmployeeCommandRepository.CreateEmployee: Input Parameters: {Request}", JsonConvert.SerializeObject(request));
                using var connection = await _dbConnectionFactory.GetOpenConnection(cancellationToken);

                var parameters = new DynamicParameters();
                var jsonData = JsonConvert.SerializeObject(request);
                parameters.Add("@EmployeeJson", jsonData, DbType.String);

                var result = await connection.QuerySingleOrDefaultAsync<UpdateEmployeeResponse>(DBQueries.UpdateEmployee, parameters, commandType: CommandType.StoredProcedure);

                return result;
            }
            catch (Exception ex)
            {
                var inputParams = new { request };
                _logger.LogError(ex, "Error thrown in EmployeeCommandRepository.UpdateEmployee. Input parameters: {InputParams}", JsonConvert.SerializeObject(inputParams));
                throw;
            }
        }

        public async Task<DeleteEmployeeResponse> DeleteEmployee(DeleteEmployeeRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Information in EmployeeCommandRepository.DeleteEmployee: Input Parameters: {Request}", JsonConvert.SerializeObject(request));
                using var connection = await _dbConnectionFactory.GetOpenConnection(cancellationToken);

                var parameters = new DynamicParameters();
                parameters.Add("@EmpId", request.EmpId);

                var result = await connection.QuerySingleOrDefaultAsync<DeleteEmployeeResponse>(
                    DBQueries.DeleteEmployee,
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result;
            }
            catch(Exception ex)
            {
                var inputParams = new { request };
                _logger.LogError(ex, "Error thrown in EmployeeCommandRepository.DeleteEmployee. Input parameters: {InputParams}", JsonConvert.SerializeObject(inputParams));
                throw;
            }
        }
    }
}

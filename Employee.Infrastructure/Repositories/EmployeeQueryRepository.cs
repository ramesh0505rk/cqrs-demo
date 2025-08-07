using Dapper;
using Employee.Domain.Entities;
using Employee.Infrastructure.Interfaces;
using Employee.Infrastructure.Presistence;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Infrastructure.Repositories
{
    public class EmployeeQueryRepository : IEmployeeQueryRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        private readonly ILogger<EmployeeQueryRepository> _logger;

        public EmployeeQueryRepository(IDbConnectionFactory dbConnectionFactory, ILogger<EmployeeQueryRepository> logger)
        {
            _dbConnectionFactory = dbConnectionFactory;
            _logger = logger;
        }

        public async Task<List<GetEmployeeListResponse>> GetEmployeeList(GetEmployeeListRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Information in EmployeeQueryRepository.GetEmployeeList: Input Parameters: {Request}", JsonConvert.SerializeObject(request));
                using var connection = await _dbConnectionFactory.GetOpenConnection(cancellationToken);

                var parameters = new DynamicParameters();
                parameters.Add("@Page", request.Page);
                parameters.Add("@PageSize", request.PageSize);

                var result = await connection.QueryAsync<GetEmployeeListResponse>(
                    DBQueries.GetEmployeeList,
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure);

                return result.ToList() ?? new List<GetEmployeeListResponse>();

            }
            catch (Exception ex)
            {
                var inputParams = new { request };
                _logger.LogError(ex, "Error thrown in EmployeeQueryRepository.GetEmployeeList. Input parameters: {InputParams}", JsonConvert.SerializeObject(inputParams));
                throw;
            }
        }
    }
}

using Employee.Application.Operations.Commands.Requests;
using Employee.Application.Operations.Queries.Requests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmployeeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        #region Queries

        /// <summary>
        /// Retrieves a list of employee details.
        /// </summary>
        /// <param name="request">Query parameters for filtering the employee list by page and page size.</param>
        /// <returns>Returns a filtered list of employee details.</returns>
        [HttpGet("GetEmployeeList")]
        public async Task<IActionResult> GetEmployeeList([FromQuery] GetEmployeeListQuery request)
        {
            return Ok(await _mediator.Send(request));
        }

        #endregion

        #region Commands
        /// <summary>
        /// Create a new employee record.
        /// </summary>
        /// <param name="request">Body parameters for creating new employee</param>
        /// <returns>Returns a success response if the employee is created</returns>
        [HttpPost("CreateEmployee")]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeCommand request)
        {
            return Ok(await _mediator.Send(request));
        }

        /// <summary>
        /// Updates a specific employee by their EmpId.
        /// </summary>
        /// <param name="empId">The ID of the employee to update.</param>
        /// <param name="request">The updated employee information.</param>
        /// <returns>Returns the result of the update operation.</returns>
        [HttpPatch("{empId}")]
        public async Task<IActionResult> UpdateEmployeeById(Guid empId, [FromBody] UpdateEmployeeCommand request)
        {
            request.EmpId = empId;
            return Ok(await _mediator.Send(request));
        }

        /// <summary>
        /// Deletes employee data by EmpId
        /// </summary>
        /// <param name="empId">The ID of the employee to delete.</param>
        /// <returns>Returns the result of the delete operation.</returns>
        [HttpDelete("{empId}")]
        public async Task<IActionResult> DeleteEmployeeById(Guid empId)
        {
            var request = new DeleteEmployeeCommand()
            {
                EmpId = empId
            };
            return Ok(await _mediator.Send(request));
        }
        #endregion
    }
}
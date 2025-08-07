using Employee.Application.Operations.Commands.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Validators
{
    public class DeleteEmployeeRequestValidator : AbstractValidator<DeleteEmployeeCommand>
    {
        public DeleteEmployeeRequestValidator()
        {
            RuleFor(x => x.EmpId)
                .NotNull()
                .WithMessage("EmpId must not be null")
                .NotEmpty()
                .WithMessage("EmpId must not be empty");
        }
    }
}

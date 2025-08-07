using Employee.Application.Operations.Commands.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Validators
{
    public class UpdateEmployeeRequestValidator : AbstractValidator<UpdateEmployeeCommand>
    {
        public UpdateEmployeeRequestValidator()
        {
            RuleFor(x => x.Name)
                 .NotEmpty()
                 .WithMessage("Name must not be empty")
                 .NotNull()
                 .WithMessage("Name must not be null");

            RuleFor(x => x.Role)
                .NotEmpty()
                .WithMessage("Role must not be empty")
                .NotNull()
                .WithMessage("Role must not be null");

            RuleFor(x => x.Department)
                .NotEmpty()
                .WithMessage("Department must not be empty")
                .NotNull()
                .WithMessage("Department must not be null");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email must not be empty")
                .NotNull()
                .WithMessage("Email must not be null");
        }
    }
}

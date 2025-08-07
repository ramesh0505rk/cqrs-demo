using Employee.Application.Operations.Queries.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Validators
{
    public class GetEmployeeListRequestValidator : AbstractValidator<GetEmployeeListQuery>
    {
        public GetEmployeeListRequestValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThan(0)
                    .WithMessage("Page number must be greater than 0.")
                .NotEmpty()
                    .WithMessage("Page number cannot be empty.")
                .NotNull()
                    .WithMessage("Page number cannot be null.");

            RuleFor(x => x.PageSize)
                .GreaterThan(0)
                    .WithMessage("Page size must be greater than 0.")
                .NotEmpty()
                    .WithMessage("Page size cannot be empty.")
                .NotNull()
                    .WithMessage("Page size cannot be null.");
        }
    }
}

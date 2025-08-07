using AutoMapper;
using Employee.Application.Operations.Commands.Requests;
using Employee.Application.Operations.Queries.Requests;
using Employee.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Mapper
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            #region Command
            CreateMap<CreateEmployeeCommand, CreateEmployeeRequest>();
            CreateMap<UpdateEmployeeCommand, UpdateEmployeeRequest>();
            CreateMap<DeleteEmployeeCommand, DeleteEmployeeRequest>();
            #endregion

            #region Query
            CreateMap<GetEmployeeListQuery, GetEmployeeListRequest>();
            #endregion
        }
    }
}

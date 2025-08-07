using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Infrastructure
{
    public static class DBQueries
    {
        public const string GetEmployeeList = "Employee.dbo.Usp_GetEmployeeList";
        public const string CreateEmployee = "Employee.dbo.Usp_CreateEmployee";
        public const string UpdateEmployee = "Employee.dbo.Usp_UpdateEmployee";
        public const string DeleteEmployee = "Employee.dbo.Usp_DeleteEmployee";
    }
}

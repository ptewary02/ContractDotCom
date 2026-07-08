using ContractDotCom.DataAccess.Entities;

namespace ContractDotCom.DataAccess
{
    public interface IEmployeeRepository
    {
        /// <summary>Adds employee details in table.</summary>
        bool AddEmployee(EmployeeDetails employeeDetailsObject);

        /// <summary>Gets list of all employees.</summary>
        List<EmployeeDetails> GetEmployee_Details();

        /// <summary>Updates the employee details according to parameter.</summary>
        bool UpdateEmployee(EmployeeDetails employeeDetailsObject);

        /// <summary>Deletes the employee detail from table.</summary>
        bool DeleteEmployee(int employeeID);

        /// <summary>Gets the specific employee based on parameter.</summary>
        EmployeeDetails? GetEmployeeByID(int employeeID);

        /// <summary>Searches employees by name and/or company using the CETDB stored procedure.</summary>
        List<EmployeeDetails> SearchEmployee(string? searchName, string? searchCompany);
    }
}

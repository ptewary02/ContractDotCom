using ContractDotCom.DataAccess.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ContractDotCom.DataAccess
{
    /// <summary>
    /// Repository implementation for Employee_Details, backed by Entity Framework Core.
    /// Search operations use the dbo.usp_SearchEmployee stored procedure per spec.
    /// </summary>
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly CETDbContext _context;
        private readonly ILogger<EmployeeRepository>? _logger;

        public EmployeeRepository(CETDbContext context, ILogger<EmployeeRepository>? logger = null)
        {
            _context = context;
            _logger = logger;
        }

        public bool AddEmployee(EmployeeDetails employeeDetailsObject)
        {
            try
            {
                _context.EmployeeDetails.Add(employeeDetailsObject);
                return _context.SaveChanges() > 0;
            }
            catch (DbUpdateException ex)
            {
                _logger?.LogError(ex, "Database error while adding employee {Name}", employeeDetailsObject.Employee_Full_Name);
                return false;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected error while adding employee {Name}", employeeDetailsObject.Employee_Full_Name);
                return false;
            }
        }

        public List<EmployeeDetails> GetEmployee_Details()
        {
            try
            {
                return _context.EmployeeDetails
                    .AsNoTracking()
                    .OrderBy(e => e.Employee_Full_Name)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error retrieving employee list");
                return new List<EmployeeDetails>();
            }
        }

        public bool UpdateEmployee(EmployeeDetails employeeDetailsObject)
        {
            try
            {
                var existing = _context.EmployeeDetails
                    .FirstOrDefault(e => e.Employee_ID == employeeDetailsObject.Employee_ID);

                if (existing is null)
                {
                    return false;
                }

                existing.Employee_Full_Name = employeeDetailsObject.Employee_Full_Name;
                existing.Employee_Address = employeeDetailsObject.Employee_Address;
                existing.Employee_Phone = employeeDetailsObject.Employee_Phone;
                existing.Employee_Company = employeeDetailsObject.Employee_Company;
                existing.Employee_Join_Date = employeeDetailsObject.Employee_Join_Date;
                existing.Employee_Experience = employeeDetailsObject.Employee_Experience;
                existing.Employee_Career_Level = employeeDetailsObject.Employee_Career_Level;
                existing.Employee_Skill = employeeDetailsObject.Employee_Skill;
                existing.Off_Shore_Start_Date = employeeDetailsObject.Off_Shore_Start_Date;
                existing.Off_Shore_End_Date = employeeDetailsObject.Off_Shore_End_Date;

                return _context.SaveChanges() > 0;
            }
            catch (DbUpdateException ex)
            {
                _logger?.LogError(ex, "Database error while updating employee {Id}", employeeDetailsObject.Employee_ID);
                return false;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected error while updating employee {Id}", employeeDetailsObject.Employee_ID);
                return false;
            }
        }

        public bool DeleteEmployee(int employeeID)
        {
            try
            {
                var existing = _context.EmployeeDetails
                    .FirstOrDefault(e => e.Employee_ID == employeeID);

                if (existing is null)
                {
                    return false;
                }

                _context.EmployeeDetails.Remove(existing);
                return _context.SaveChanges() > 0;
            }
            catch (DbUpdateException ex)
            {
                _logger?.LogError(ex, "Database error while deleting employee {Id}", employeeID);
                return false;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected error while deleting employee {Id}", employeeID);
                return false;
            }
        }

        public EmployeeDetails? GetEmployeeByID(int employeeID)
        {
            try
            {
                return _context.EmployeeDetails
                    .AsNoTracking()
                    .FirstOrDefault(e => e.Employee_ID == employeeID);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error retrieving employee {Id}", employeeID);
                return null;
            }
        }

        public List<EmployeeDetails> SearchEmployee(string? searchName, string? searchCompany)
        {
            try
            {
                var nameParam = new SqlParameter("@SearchName", (object?)searchName ?? DBNull.Value);
                var companyParam = new SqlParameter("@SearchCompany", (object?)searchCompany ?? DBNull.Value);

                return _context.EmployeeDetails
                    .FromSqlRaw("EXEC dbo.usp_SearchEmployee @SearchName, @SearchCompany", nameParam, companyParam)
                    .AsNoTracking()
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error searching employees. Name={Name}, Company={Company}", searchName, searchCompany);
                return new List<EmployeeDetails>();
            }
        }
    }
}

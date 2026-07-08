using ContractDotCom.DataAccess;
using ContractDotCom.DataAccess.Entities;
using ContractDotCom.Web.Filters;
using ContractDotCom.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContractDotCom.Web.Controllers
{
    [RequireLogin]
    public class CETController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ILogger<CETController> _logger;

        public CETController(IEmployeeRepository employeeRepository, ILogger<CETController> logger)
        {
            _employeeRepository = employeeRepository;
            _logger = logger;
        }

        // GET: /CET/ListAllEmployee
        // To display all employee details. Also handles search by name / company.
        [HttpGet]
        public IActionResult ListAllEmployee(string? searchName, string? searchCompany)
        {
            try
            {
                List<EmployeeDetails> employees;

                if (!string.IsNullOrWhiteSpace(searchName) || !string.IsNullOrWhiteSpace(searchCompany))
                {
                    employees = _employeeRepository.SearchEmployee(searchName, searchCompany);
                }
                else
                {
                    employees = _employeeRepository.GetEmployee_Details();
                }

                var vm = new EmployeeSearchViewModel
                {
                    SearchName = searchName,
                    SearchCompany = searchCompany,
                    Results = employees.Select(MapToViewModel).ToList()
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing employees");
                TempData["Error"] = "Unable to load employee list at this time.";
                return View(new EmployeeSearchViewModel());
            }
        }

        // GET: /CET/AddEmployee
        // Generates the view to add employee.
        [HttpGet]
        public IActionResult AddEmployee()
        {
            return View(new EmployeeDetailsViewModel());
        }

        // POST: /CET/AddEmployee
        // To add employee details into the table.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddEmployee(EmployeeDetailsViewModel edModel)
        {
            if (!ModelState.IsValid)
            {
                return View(edModel);
            }

            try
            {
                var entity = MapToEntity(edModel);
                var success = _employeeRepository.AddEmployee(entity);

                if (!success)
                {
                    ModelState.AddModelError(string.Empty, "Unable to add employee.");
                    return View(edModel);
                }

                TempData["Message"] = "Employee added successfully.";
                return RedirectToAction(nameof(ListAllEmployee));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding employee {Name}", edModel.Employee_Full_Name);
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again.");
                return View(edModel);
            }
        }

        // GET: /CET/UpdateEmployee/5
        // To display update employee details view based on empID parameter.
        [HttpGet]
        public IActionResult UpdateEmployee(int empID)
        {
            var employee = _employeeRepository.GetEmployeeByID(empID);
            if (employee is null)
            {
                TempData["Error"] = "Employee not found.";
                return RedirectToAction(nameof(ListAllEmployee));
            }

            return View(MapToViewModel(employee));
        }

        // POST: /CET/UpdateEmployee
        // To update employee details based on parameter.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateEmployee(EmployeeDetailsViewModel edExisting)
        {
            if (!ModelState.IsValid)
            {
                return View(edExisting);
            }

            try
            {
                var entity = MapToEntity(edExisting);
                var success = _employeeRepository.UpdateEmployee(entity);

                if (!success)
                {
                    ModelState.AddModelError(string.Empty, "Unable to update employee.");
                    return View(edExisting);
                }

                // Save button should save the updated details to table and redirect to list.
                TempData["Message"] = "Employee updated successfully.";
                return RedirectToAction(nameof(ListAllEmployee));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee {Id}", edExisting.Employee_ID);
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again.");
                return View(edExisting);
            }
        }

        // GET: /CET/DetailsEmployee/5
        // To display details of employee object based on parameter.
        [HttpGet]
        public IActionResult DetailsEmployee(int empID)
        {
            var employee = _employeeRepository.GetEmployeeByID(empID);
            if (employee is null)
            {
                TempData["Error"] = "Employee not found.";
                return RedirectToAction(nameof(ListAllEmployee));
            }

            return View(MapToViewModel(employee));
        }

        // GET: /CET/DeleteEmployee/5
        // To display details of employee object based on parameter for delete action.
        [HttpGet]
        public IActionResult DeleteEmployee(int empID)
        {
            var employee = _employeeRepository.GetEmployeeByID(empID);
            if (employee is null)
            {
                TempData["Error"] = "Employee not found.";
                return RedirectToAction(nameof(ListAllEmployee));
            }

            return View(MapToViewModel(employee));
        }

        // POST: /CET/DeleteEmployeeConfirm
        // To delete details of employee object based on parameter.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteEmployeeConfirm(int empID)
        {
            try
            {
                var success = _employeeRepository.DeleteEmployee(empID);

                if (!success)
                {
                    TempData["Error"] = "Unable to delete employee.";
                }
                else
                {
                    // Delete button should delete the data from table and redirect to list.
                    TempData["Message"] = "Employee deleted successfully.";
                }

                return RedirectToAction(nameof(ListAllEmployee));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee {Id}", empID);
                TempData["Error"] = "An unexpected error occurred. Please try again.";
                return RedirectToAction(nameof(ListAllEmployee));
            }
        }

        // ---------------------------------------------------------------
        // Mapping helpers
        // ---------------------------------------------------------------
        private static EmployeeDetailsViewModel MapToViewModel(EmployeeDetails e) => new()
        {
            Employee_ID = e.Employee_ID,
            Employee_Full_Name = e.Employee_Full_Name,
            Employee_Address = e.Employee_Address,
            Employee_Phone = e.Employee_Phone,
            Employee_Company = e.Employee_Company,
            Employee_Join_Date = e.Employee_Join_Date,
            Employee_Experience = e.Employee_Experience,
            Employee_Career_Level = e.Employee_Career_Level,
            Employee_Skill = e.Employee_Skill,
            Off_Shore_Start_Date = e.Off_Shore_Start_Date,
            Off_Shore_End_Date = e.Off_Shore_End_Date
        };

        private static EmployeeDetails MapToEntity(EmployeeDetailsViewModel vm) => new()
        {
            Employee_ID = vm.Employee_ID,
            Employee_Full_Name = vm.Employee_Full_Name,
            Employee_Address = vm.Employee_Address,
            Employee_Phone = vm.Employee_Phone,
            Employee_Company = vm.Employee_Company,
            Employee_Join_Date = vm.Employee_Join_Date,
            Employee_Experience = vm.Employee_Experience,
            Employee_Career_Level = vm.Employee_Career_Level,
            Employee_Skill = vm.Employee_Skill,
            Off_Shore_Start_Date = vm.Off_Shore_Start_Date,
            Off_Shore_End_Date = vm.Off_Shore_End_Date
        };
    }
}

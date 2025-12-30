using EmployeeMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
namespace EmployeeMvcApp.Controllers
{
    public class EmployeesController : Controller
    {
        public IActionResult List()
        {
            return View();
        }
        //Employees/GetAll
        [HttpGet]
        public IActionResult GetAll()
        {
            var employeeList = new List<Employee>
            {
                new Employee { ID = 1, FirstName = "Ali", LastName = "Khan", CNIC = "17301-1234567-1", FatherName = "Ahmed Khan" },
                new Employee { ID = 2, FirstName = "Sara", LastName = "Khan", CNIC = "21202-2345678-2", FatherName = "Muhammad Ali" },
                new Employee { ID = 3, FirstName = "Usman", LastName = "Khan", CNIC = "22202-3456789-3", FatherName = "Bilal Khan" }
            };
            return Json(employeeList);
        }
    }
}


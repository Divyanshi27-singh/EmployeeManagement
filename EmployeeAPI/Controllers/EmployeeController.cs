using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly List<Employee> employees=new ()
        {
            new Employee
            {
                Id=1,
                Name="Divyanshi",
                Department="CSE",
                Designation="Student",
                Salary=85000
            },
             new Employee
            {
                Id=2,
                Name="Muskan",
                Department="Mechanical",
                Designation="Professor",
                Salary=90000
            }
            ,
            new Employee
            {
                Id=3,
                Name="Ansh",
                Department="Civil",
                Designation="Employee",
                Salary=300000
            }
        };

        [HttpGet]
        public ActionResult<List<Employee>>GetEmployees()
        {
            return Ok(employees);
        }
        
        [HttpGet("id")]
        public ActionResult<List<Employee>>GetEmployeesById(int id)
        {
           var employee=employees.FirstOrDefault(t=>t.Id==id);
           if(employee==null)
            {
                return NotFound("Employee Not Found");
            }
            return Ok(employee);
        }


    }
}
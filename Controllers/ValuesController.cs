using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using serilization_and_deserlization.model;
using System.Text.Json;
namespace serilization_and_deserlization.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        [HttpGet("serilization")]

        public async Task<IActionResult> getemployeedetails()//([fromQuery] employee employeedetails)
        {//collection intilizer
            Employee empojb = new Employee()// creating instance of class in method
            {
                empid = 1,
                name = "bala",
                age = 28
            };

            var empjson = JsonSerializer.Serialize(empojb);//converting object data to jason and return json details

            return Ok(empjson);

        }
        public async Task<IActionResult> getemployeedetails1()//([fromQuery] employee employeedetails)
        {//collection intilizer
            Employee empojb1 = new Employee()// creating instance of class in method
            {
                empid = 1,
                name = "bala",
                age = 28
            };

            var empjson = JsonSerializer.Serialize<Employee>(empojb1);//converting object data to jason and return json details
            var empjsontoobj1 = JsonSerializer.Deserialize<Employee>(empjson);//converting object data to jason and return json details
            return Ok(empjsontoobj1);
        }
    }
}

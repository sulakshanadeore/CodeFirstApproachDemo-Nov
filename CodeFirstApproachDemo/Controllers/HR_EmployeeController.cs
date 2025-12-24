using CodeFirstApproachDemo.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CodeFirstApproachDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HR_EmployeeController : ControllerBase
    {
        IEmployeeOperations _operations;
        public HR_EmployeeController(IEmployeeOperations operations)
        {
                _operations = operations;   
        }
        // GET: api/<HR_EmployeeController>
        [HttpGet]
        public IEnumerable<Employee> Get()
        {
            IEnumerable<Employee> list= _operations.ListAllEmployess();

         
            return list;
           
        }

        // GET api/<HR_EmployeeController>/5
        [HttpGet("{id}")]
        public Employee Get(int id)
        {
            return _operations.FindEmployeeByID(id);    
        }

        // POST api/<HR_EmployeeController>
        [HttpPost]
        public void Post([FromBody] Employee emp)
        {
            _operations.CreateEmployee(emp);
        }

        // PUT api/<HR_EmployeeController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Employee emp)
        {
            _operations.UpdateEmployee(id, emp);
        }

        // DELETE api/<HR_EmployeeController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            _operations.DeleteEmployee(id);
        }
    }
}

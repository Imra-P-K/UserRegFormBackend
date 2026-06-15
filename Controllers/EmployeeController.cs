using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserRegForm.Data;
using UserRegForm.Model;

namespace UserRegForm.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/[controller]/[action]")]

    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;

        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            return await _context.Employee.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var customer = await _context.Employee.FindAsync(id);
            if (customer == null) return NotFound();
            return customer;
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> PostEmployee(Employee employee)
        {
            _context.Employee.Add(employee);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployee(int id, Employee employee)
        {
            if (id != employee.Id) return BadRequest();
            _context.Entry(employee).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var customer = await _context.Employee.FindAsync(id);
            if (customer == null) return NotFound();

            _context.Employee.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpGet("{id}")] //get all
        public async Task<ActionResult<cityDto>> GetFormData(int id)
        {
            var cities = await _context.city.ToListAsync();

            var dto = new cityDto
            {
                Form = new Employee(),
                Cities = cities
            };

            return Ok(dto);
        }
    }


}



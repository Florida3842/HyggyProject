using HyggyProject.Data;
using HyggyProject.Models;
using HyggyProject.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("employees")]
    [Authorize(Roles = "Admin")]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public EmployeesController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAll()
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            return Ok(employees.Select(MapEmployee));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> GetById(int id)
        {
            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return employee == null ? NotFound() : Ok(MapEmployee(employee));
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Create([FromBody] EmployeeSaveDto dto)
        {
            var validationError = await ValidateEmployeeAsync(dto);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var employee = new Employee();
            ApplyEmployee(employee, dto);
            employee.CreatedAt = DateTime.UtcNow;

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, MapEmployee(employee));
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> Update(int id, [FromBody] EmployeeSaveDto dto)
        {
            var validationError = await ValidateEmployeeAsync(dto, id);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            ApplyEmployee(employee, dto);
            await _context.SaveChangesAsync();

            return Ok(MapEmployee(employee));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private async Task<string?> ValidateEmployeeAsync(EmployeeSaveDto dto, int? currentId = null)
        {
            var login = (dto.Email ?? dto.Login)?.Trim();
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return "Employee name is required.";
            }

            if (string.IsNullOrWhiteSpace(login) || !login.Contains('@') || login.Count(x => x == '@') != 1)
            {
                return "Valid employee email is required.";
            }

            if (string.IsNullOrWhiteSpace(dto.Position))
            {
                return "Employee position is required.";
            }

            if (!string.IsNullOrWhiteSpace(dto.Phone) && new string(dto.Phone.Where(char.IsDigit).ToArray()).Length < 10)
            {
                return "Valid employee phone is required.";
            }

            var loginExists = await _context.Employees.AnyAsync(x => x.Login == login && (!currentId.HasValue || x.Id != currentId.Value));
            if (loginExists)
            {
                return "Employee email already exists.";
            }

            if (!string.IsNullOrWhiteSpace(dto.Store))
            {
                var storeExists = await _context.Stores.AnyAsync(x => x.Name == dto.Store.Trim());
                if (!storeExists)
                {
                    return "Selected store does not exist.";
                }
            }

            return null;
        }

        private static void ApplyEmployee(Employee employee, EmployeeSaveDto dto)
        {
            employee.Name = dto.Name.Trim();
            employee.Login = (dto.Email ?? dto.Login).Trim();
            employee.Pin = string.IsNullOrWhiteSpace(dto.Pin) ? "111" : dto.Pin.Trim();
            employee.Position = dto.Position.Trim();
            employee.Store = string.IsNullOrWhiteSpace(dto.Store) ? null : dto.Store.Trim();
            employee.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();
            employee.LastLogin = string.IsNullOrWhiteSpace(dto.LastLogin) ? employee.LastLogin ?? "—" : dto.LastLogin.Trim();
            employee.UpdatedAt = DateTime.UtcNow;
        }

        private static EmployeeDto MapEmployee(Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Login = employee.Login,
                Email = employee.Login,
                Pin = employee.Pin,
                Position = employee.Position,
                Store = employee.Store,
                Phone = employee.Phone,
                LastLogin = employee.LastLogin
            };
        }
    }
}

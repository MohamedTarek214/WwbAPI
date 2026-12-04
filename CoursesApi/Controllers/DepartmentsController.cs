using CoursesApi.Data.DBContext;
using CoursesApi.Entites;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoursesApi.DTOs;
namespace CoursesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly CrsDbContext _context;

        public DepartmentsController(CrsDbContext context)
        {
            _context = context;
        }

        // GET: api/departments/serialization
        [HttpGet("serialization")]
        public IActionResult GetWithSerialization()
        {
            var departments = _context.Departments
                .Include(d => d.Courses)
                .ToList();

            return Ok(departments);
        }
        // GET: api/departments/dto
        [HttpGet("dto")]
        public IActionResult GetWithDto()
        {
            var departments = _context.Departments
                .Select(d => new DepartmentDto
                {
                    DepartmentName = d.Name,
                    NumberOfCourses = d.Courses.Count
                })
                .ToList();

            return Ok(departments);
        }
    }
}
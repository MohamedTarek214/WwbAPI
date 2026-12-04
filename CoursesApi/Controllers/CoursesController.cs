using CoursesApi.Data.DBContext;
using CoursesApi.Entites;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace CoursesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly CrsDbContext _context;
        public CoursesController(CrsDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult get()
        {
            var courses = _context.Courses.ToList();
            if (courses.Count == 0)
                return NotFound();

            return Ok(courses);
        }
        [HttpGet("{id}")]
        public IActionResult getById(int id)
        {
            var course = _context.Courses.FirstOrDefault(e => e.ID == id);
            if (course == null)
                return NotFound();

            return Ok(course);
        }
        [HttpGet("{name}")]
        public IActionResult couseByName(string name)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Crs_name == name);
            if (course == null)
                return NotFound();

            return Ok(course);
        }
        [HttpPost]
        public IActionResult Add(Course course)
        {
            if (course == null)
                return BadRequest();

            _context.Courses.Add(course);
            _context.SaveChanges();

            return CreatedAtAction(nameof(getById), new { id = course.ID }, course);
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Course course)
        {
            if (id != course.ID)
                return BadRequest();

            var existing = _context.Courses.Find(id);
            if (existing == null)
                return NotFound();

            existing.Crs_name = course.Crs_name;
            existing.crs_desc = course.crs_desc;
            existing.Duration = course.Duration;
            _context.SaveChanges();

            return NoContent(); 
        }

        [HttpDelete("{id}")]
        public IActionResult deleteCourse(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null)
                return NotFound();

            _context.Courses.Remove(course);
            _context.SaveChanges();

            return Ok(_context.Courses.ToList());


        }
    }
}

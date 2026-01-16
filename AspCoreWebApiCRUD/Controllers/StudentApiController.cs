using AspCoreWebApiCRUD.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace AspCoreWebApiCRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentApiController : ControllerBase
    {
        private readonly CodeFirstDbContext context;//Dependency Injection

		public StudentApiController(CodeFirstDbContext context)//Constructor Injection
		{
            this.context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetStudents()
        {
            var data = await context.Students.ToListAsync();
            return Ok(data);
		}
        [HttpGet("{id}")]//api/StudentApi/1
		public async Task<ActionResult<List<Student>>> GetStudentsById(int id)
		{
            var student = await context.Students.FindAsync(id);
            if(student == null)
            {
                return NotFound();
            }
            else
            {
				return Ok(new List<Student> { student });
			}
		}

		[HttpPost]
		public async Task<ActionResult<List<Student>>> CreateStudent(Student std)
		{
			await context.Students.AddAsync(std);
			await context.SaveChangesAsync();
			return Ok(std);
		}

		[HttpPut("{id}")]
		public async Task<ActionResult<List<Student>>> UpdateStudent(int id,Student std)
		{

			if(id != std.Id)
			{
				return BadRequest();
			}
			context.Entry(std).State = EntityState.Modified;
			await context.SaveChangesAsync();
			return Ok(std);
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<List<Student>>> DeleteStudent(int id, Student std)
		{

			var data = await context.Students.FindAsync(id);
			if(data == null)
			{
				return NotFound();
			}
			context.Students.Remove(data);
			await context.SaveChangesAsync();
			return Ok(data);

		}



	}
}

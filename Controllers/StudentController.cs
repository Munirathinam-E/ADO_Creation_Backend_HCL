using ForReferenceADO.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ForReferenceADO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private IConfiguration configuration;
        MySqlConnection connection;
        public StudentController(IConfiguration configuration)
        {
            this.configuration = configuration;
            var conStr = configuration.GetConnectionString("DefaultConnection");
            connection = new MySqlConnection(conStr);
            connection.Open();
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            string query = "Select * from students";
            var cmd = new MySqlCommand(query, connection);
            var reader = cmd.ExecuteReader();
            List<Student> students = new List<Student>();
            while (reader.Read())
            {
                var student = new Student
                {
                    Id = reader.GetInt32("Id"),
                    StudentName = reader.GetString("StudentName"),
                    Department = reader.GetString("Department")
                };
                students.Add(student);

            }
            return Ok(students);
        }

        [HttpPost]
        public IActionResult CreateStudent([FromBody] Student student)
        {
            string query = "Insert into students value(@id, @name, @dept)";
            var cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", student.Id);
            cmd.Parameters.AddWithValue("@name", student.StudentName);
            cmd.Parameters.AddWithValue("@dept", student.Department);
            int count = cmd.ExecuteNonQuery();
            if (count == 1)
            {
                return Ok(student);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateStudent(int id, Student student)
        {
            string query = "update students set StudentName=@name,Department=@dept where Id=@id";
            var cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", student.Id);
            cmd.Parameters.AddWithValue("@name", student.StudentName);
            cmd.Parameters.AddWithValue("@dept", student.Department);
            int count = cmd.ExecuteNonQuery();
            if (count == 1)
            {
                return Ok(student);
            }
            else
            {
                return BadRequest();
            }
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            string query = "Delete from Students where Id=@id";
            var cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Id", id);
            int count = cmd.ExecuteNonQuery();
            if (count == 1)
            {
                return Ok(new { message = "Deleted successfully" });
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            string query = "Select * from Students where Id=@id";
            var cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", id);
            var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var student = new Student
                {
                    Id = reader.GetInt32("Id"),
                    StudentName = reader.GetString("StudentName"),
                    Department = reader.GetString("Department")
                };
                return Ok(student);
            }
            else
            {
                return BadRequest();
            }
        }

    }
}

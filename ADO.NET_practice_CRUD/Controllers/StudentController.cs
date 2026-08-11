using ADO.NET_practice_CRUD.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;

namespace ADO.NET_practice_CRUD.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return Content("Student registered succesfully");
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(StudentModel student)
        {
            //List<StudentModel> stdmdl = new List<StudentModel>();
            string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ADO.NET_practice_CRUD_DB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"INSERT INTO StudentDB (Name,Age,Email) VALUES (@Name,@Age,@Email)";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", student.Name);
            command.Parameters.AddWithValue("@Age", student.Age);
            command.Parameters.AddWithValue("@Email", student.Email);


            connection.Open();
            command.ExecuteNonQuery();
            connection.Close(); // u can use the using keyword so that u need not to close the connection manually

            return RedirectToAction("SelectStudent");
        }

        //Read operation
        public IActionResult SelectStudent()
        {
            List<StudentModel> students = new List<StudentModel>();
            string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ADO.NET_practice_CRUD_DB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

            string query = @"SELECT Id,Name,Age,Email FROM StudentDB";

            using SqlConnection connection = new SqlConnection(connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while(reader.Read())
            {
                StudentModel student = new StudentModel
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString() ?? "",
                    Age = Convert.ToInt32(reader["Age"]),
                    Email= reader["Email"].ToString() ?? "" //used ?? "" to avoid the warnings of possible null reference assignement
                };
                students.Add(student);
            }
            return View(students);
        }

        [HttpGet] //by defualt HttpGet
        public IActionResult Edit(int id)
        {
            StudentModel student = new StudentModel();

            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ADO.NET_practice_CRUD_DB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

            string query = @"SELECT Id, Name, Age, Email
                     FROM StudentDB
                     WHERE Id = @Id";

            using SqlConnection connection = new SqlConnection(connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                StudentModel std = new StudentModel
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = Convert.ToString(reader["Name"]) ?? "",
                    Age = Convert.ToInt32(reader["Age"]),
                    Email = Convert.ToString(reader["Email"]) ?? ""
                };
                
            }

            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(StudentModel student)
        {
            string connectionString =
                @"Data Source=(localdb)\MSSQLLocalDB;
          Initial Catalog=ADO.NET_practice_CRUD_DB;
          Integrated Security=True;
          Connect Timeout=30;
          Encrypt=True;
          Trust Server Certificate=False;
          Application Intent=ReadWrite;
          Multi Subnet Failover=False;
          Command Timeout=30";

            string query = @"UPDATE StudentDB
                     SET Name = @Name,
                         Age = @Age,
                         Email = @Email
                     WHERE Id = @Id";

            using SqlConnection connection = new SqlConnection(connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", student.Id);
            command.Parameters.AddWithValue("@Name", student.Name);
            command.Parameters.AddWithValue("@Age", student.Age);
            command.Parameters.AddWithValue("@Email", student.Email);

            connection.Open();
            command.ExecuteNonQuery();

            return RedirectToAction("SelectStudent");
        
    }
        public IActionResult Delete(int id)
        {
            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;
          Initial Catalog=ADO.NET_practice_CRUD_DB;
          Integrated Security=True;
          Connect Timeout=30;
          Encrypt=True;
          Trust Server Certificate=False;
          Application Intent=ReadWrite;
          Multi Subnet Failover=False;
          Command Timeout=30";

            using SqlConnection connection = new SqlConnection(connectionString);
            string query = @"DELETE FROM StudentDB WHERE Id = @Id";
            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", id);
            connection.Open();
            command.ExecuteNonQuery();

            return RedirectToAction("SelectStudent");
        }
    }
}

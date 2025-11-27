using System.Data;
using Domain.Entities;
using Application.Interfaces;
using Infrastructure.Database;
using Microsoft.Data.SqlClient;

namespace Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly SqlConnectionFactory _factory;

        public StudentRepository(SqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public IEnumerable<Student> GetAll()
        {
            var list = new List<Student>();
            using var con = _factory.Create();
            using var cmd = new SqlCommand("sp_GetStudents", (SqlConnection)con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Student
                {
                    ID = Convert.ToInt32(rd["ID"]),
                    Name = rd["Name"].ToString(),
                    Course = rd["Course"].ToString(),
                    Class = rd["Class"].ToString(),
                    Contact = rd["Contact"].ToString()
                });
            }
            return list;
        }

        public void Add(Student s)
        {
            using var con = _factory.Create();
            using var cmd = new SqlCommand("sp_AddStudent", (SqlConnection)con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Name", s.Name);
            cmd.Parameters.AddWithValue("@Course", s.Course);
            cmd.Parameters.AddWithValue("@Class", s.Class);
            cmd.Parameters.AddWithValue("@Contact", s.Contact);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Student s)
        {
            using var con = _factory.Create();
            using var cmd = new SqlCommand("sp_UpdateStudent", (SqlConnection)con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ID", s.ID);
            cmd.Parameters.AddWithValue("@Name", s.Name);
            cmd.Parameters.AddWithValue("@Course", s.Course);
            cmd.Parameters.AddWithValue("@Class", s.Class);
            cmd.Parameters.AddWithValue("@Contact", s.Contact);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var con = _factory.Create();
            using var cmd = new SqlCommand("sp_DeleteStudent", (SqlConnection)con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ID", id);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}

using Domain.Entities;
using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Student> GetAll() => _repo.GetAll();
        public void Add(Student s) => _repo.Add(s);
        public void Update(Student s) => _repo.Update(s);
        public void Delete(int id) => _repo.Delete(id);
    }
}

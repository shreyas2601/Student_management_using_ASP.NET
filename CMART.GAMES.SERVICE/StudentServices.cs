using System.Collections.Generic;
using CMART.GAMES.CORE;
using CMART.GAMES.INFRASTRUCTURE;

namespace CMART.GAMES.SERVICE
{
    // StudentServices implements IStudentServices to provide CRUD operations for Student entities.
    public class StudentServices : IStudentServices
    {
        private readonly IStudentRepo _repo;

        // Constructor with dependency injection for the student repository
        public StudentServices(IStudentRepo repo)
        {
            _repo = repo;
        }

        // Create adds a new Student entity using the repository

        public Student Create(Student student) => _repo.Create(student);

        public List<Student> Get() => _repo.Get();

        public Student Get(string id) => _repo.Get(id);

        public void Remove(string id) => _repo.Remove(id);

        public void Update(string id, Student student) => _repo.Update(id, student);
    }
}
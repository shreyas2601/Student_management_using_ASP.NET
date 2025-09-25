using System.Collections.Generic;
using CMART.GAMES.CORE;

namespace CMART.GAMES.INFRASTRUCTURE
{// IStudentRepo defines the CRUD operations for Student entities.
    public interface IStudentRepo
    {
        List<Student> Get();
        Student Get(string id);
        Student Create(Student student);
        void Update(string id, Student student);
        void Remove(string id);
    }
}

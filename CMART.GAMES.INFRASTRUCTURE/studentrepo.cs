using System.Collections.Generic;
using CMART.GAMES.CORE;
using MongoDB.Bson;
using MongoDB.Driver; // Ensure this using directive is present

namespace CMART.GAMES.INFRASTRUCTURE
{// StudentRepo implements IStudentRepo to manage Student entities in MongoDB.
    public class StudentRepo : IStudentRepo
    {
        private readonly IMongoCollection<Student> _collection;

        // Constructor initializes the MongoDB collection using provided settings and client.

        public StudentRepo(IStudentStoreDatabaseSettings settings, IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase(settings.DatabaseName);
            _collection = database.GetCollection<Student>(settings.studentsCollectionName);
        }
        // Create adds a new Student to the collection, generating a new Id if necessary.
        public Student Create(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.Id) || !ObjectId.TryParse(student.Id, out _))
            {
                student.Id = ObjectId.GenerateNewId().ToString();
            }
            _collection.InsertOne(student);
            return student;
        }
        // Get retrieves all Student entities from the collection.
        public List<Student> Get()
        {
            return _collection.Find(_ => true).ToList();
        }
        // Get retrieves a specific Student by Id.
        public Student Get(string id)
        {
            return _collection.Find<Student>(s => s.Id == id).FirstOrDefault();
        }

        public void Remove(string id)
        {
            _collection.DeleteOne(s => s.Id == id);
        }
        // Update replaces an existing Student entity identified by Id with the provided Student object.
        public void Update(string id, Student student)
        {
            _collection.ReplaceOne(s => s.Id == id, student);
        }
    }
}

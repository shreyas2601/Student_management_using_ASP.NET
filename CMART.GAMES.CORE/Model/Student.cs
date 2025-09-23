using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CMART.GAMES.CORE
{
    [BsonIgnoreExtraElements]
    public class Student
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("name")]
        [Required(ErrorMessage = "Student name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("age")]
        [Range(5, 100, ErrorMessage = "Age must be between 5 and 100")]
        public int Age { get; set; }

        [BsonElement("isgraduated")]
        public bool Isgraduated { get; set; }

        [BsonElement("Gender")]
        [Required(ErrorMessage = "Gender is required")]
        [StringLength(20, ErrorMessage = "Gender cannot exceed 20 characters")]
        public string Gender { get; set; } = string.Empty;

        [BsonElement("courses")]
        [MinLength(1, ErrorMessage = "At least one course must be specified")]
        public string[]? Courses { get; set; }
    }
}

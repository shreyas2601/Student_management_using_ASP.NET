using System.Collections.Generic;
using System.Threading;
using CMART.GAMES.CORE;
using CMART.GAMES.INFRASTRUCTURE;
using MongoDB.Driver;
using Moq;
using Xunit;

namespace CMART.GAMES.INFRASTRUCTURE.TEST
{
    public class StudentRepoTests
    {
        public class DummySettings : IStudentStoreDatabaseSettings
        {
            public string DatabaseName { get; set; } = "test";
            public string studentsCollectionName { get; set; } = "students";
            public string ConnectionString { get; set; } = "mongodb://localhost:27017";
        }

        [Fact]
        public void Create_AddsStudentWithGeneratedId_WhenIdIsMissing()
        {
            // Arrange
            var mockCollection = new Mock<IMongoCollection<Student>>();
            var mockDatabase = new Mock<IMongoDatabase>();
            var mockClient = new Mock<IMongoClient>();

            // Setup the database/collection chain
            mockDatabase
                .Setup(db => db.GetCollection<Student>("students", null))
                .Returns(mockCollection.Object);
            mockClient
                .Setup(c => c.GetDatabase("test", null))
                .Returns(mockDatabase.Object);

            var settings = new DummySettings();
            var repo = new StudentRepo(settings, mockClient.Object);

            var student = new Student
            {
                Name = "Bob",
                Age = 22,
                Gender = "M",
                Isgraduated = false
            };

            // Act
            var result = repo.Create(student);

            // Assert: ensure repo generated an Id and InsertOne was called with the stored student
            Assert.False(string.IsNullOrWhiteSpace(result.Id));
            mockCollection.Verify(c =>
                c.InsertOne(
                    It.Is<Student>(s => s == result && !string.IsNullOrWhiteSpace(s.Id)),
                    It.IsAny<InsertOneOptions>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public void Get_ReturnsAllStudents()
        {
            // Arrange
            var students = new List<Student>
    {
        new Student { Id = "1" },
        new Student { Id = "2" }
    };

            var mockCursor = new Mock<IAsyncCursor<Student>>();
            mockCursor.Setup(_ => _.Current).Returns(students);
            mockCursor
                .SetupSequence(_ => _.MoveNext(It.IsAny<CancellationToken>()))
                .Returns(true)
                .Returns(false);

            var mockCollection = new Mock<IMongoCollection<Student>>();
            mockCollection
                .Setup(c => c.FindSync(It.IsAny<FilterDefinition<Student>>(),
                                       It.IsAny<FindOptions<Student, Student>>(),
                                       It.IsAny<CancellationToken>()))
                .Returns(mockCursor.Object);

            var mockDatabase = new Mock<IMongoDatabase>();
            mockDatabase
                .Setup(db => db.GetCollection<Student>("students", null))
                .Returns(mockCollection.Object);

            var mockClient = new Mock<IMongoClient>();
            mockClient
                .Setup(c => c.GetDatabase("test", null))
                .Returns(mockDatabase.Object);

            var settings = new DummySettings();
            var repo = new StudentRepo(settings, mockClient.Object);

            // Act
            var result = repo.Get();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("1", result[0].Id);
            Assert.Equal("2", result[1].Id);
        }

    }
}





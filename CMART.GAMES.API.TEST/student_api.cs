using System.Collections.Generic;
using CMART.GAMES.API.Controllers;
using CMART.GAMES.CORE;
using CMART.GAMES.SERVICE;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;

namespace CMART.GAMES.API.TEST
{
    public class StudentControllerTests
    {
        private static Student SampleStudent(string id = null) =>
            new Student
            {
                Id = id ?? ObjectId.GenerateNewId().ToString(),
                Name = "Alice",
                Age = 21,
                Isgraduated = false,
                Gender = "F",
                Courses = new[] { "Math" }
            };

        private StudentController CreateController(Mock<IStudentServices> mockSvc)
        {
            var mockLogger = new Mock<ILogger<StudentController>>();
            return new StudentController(mockSvc.Object, mockLogger.Object);
        }

        // ----------------- GET ALL -----------------
        [Fact]
        public void Get_ReturnsListOfStudents()
        {
            var students = new List<Student> { SampleStudent(), SampleStudent() };
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get()).Returns(students);

            var controller = CreateController(mockSvc);
            var result = controller.Get();

            Assert.IsType<ActionResult<List<Student>>>(result);
            var returned = Assert.IsType<List<Student>>(result.Value);
            Assert.Equal(2, returned.Count);
        }

        // ----------------- GET BY ID -----------------
        [Fact]
        public void Get_ById_ReturnsNotFound_WhenMissing()
        {
            var id = ObjectId.GenerateNewId().ToString();
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns((Student?)null);

            var controller = CreateController(mockSvc);
            var action = controller.Get(id);

            Assert.IsType<ActionResult<Student>>(action);
            Assert.IsType<NotFoundObjectResult>(action.Result);
        }

        [Fact]
        public void Get_ById_ReturnsStudent_WhenFound()
        {
            var id = ObjectId.GenerateNewId().ToString();
            var student = SampleStudent(id);
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns(student);

            var controller = CreateController(mockSvc);
            var action = controller.Get(id);

            Assert.Null(action.Result);
            Assert.Equal(student, action.Value);
        }

        [Fact]
        public void Get_ById_ReturnsBadRequest_WhenIdInvalid()
        {
            var id = "invalid-id"; // not a valid ObjectId
            var mockSvc = new Mock<IStudentServices>();

            var controller = CreateController(mockSvc);
            var result = controller.Get(id);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Contains("Invalid student id format", badRequest.Value?.ToString() ?? "");
        }

        // ----------------- POST -----------------
        [Fact]
        public void Post_ReturnsCreatedAtAction_WithStudent()
        {
            var student = SampleStudent();
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Create(student)).Returns(student);

            var controller = CreateController(mockSvc);
            var result = controller.Post(student);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(StudentController.Get), created.ActionName);
            Assert.Equal(student, created.Value);
        }

        // ----------------- PUT -----------------
        [Fact]
        public void Put_ReturnsNotFound_WhenStudentMissing()
        {
            var id = ObjectId.GenerateNewId().ToString();
            var student = SampleStudent(id);
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns((Student?)null);

            var controller = CreateController(mockSvc);
            var result = controller.Put(id, student);

            Assert.IsType<NotFoundObjectResult>(result.Result);
            mockSvc.Verify(s => s.Update(It.IsAny<string>(), It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public void Put_ReturnsBadRequest_WhenIdInvalid()
        {
            var id = "invalid-id";
            var student = SampleStudent();
            var mockSvc = new Mock<IStudentServices>();

            var controller = CreateController(mockSvc);
            var result = controller.Put(id, student);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Contains("Invalid student id format", badRequest.Value?.ToString() ?? "");
        }

        // ----------------- DELETE -----------------
        [Fact]
        public void Delete_ReturnsOk_WhenStudentExists()
        {
            var id = ObjectId.GenerateNewId().ToString();
            var student = SampleStudent(id);
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns(student);

            var controller = CreateController(mockSvc);
            var result = controller.Delete(id);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Contains(id, ok.Value?.ToString() ?? string.Empty);
            mockSvc.Verify(s => s.Remove(student.Id), Times.Once);
        }

        [Fact]
        public void Delete_ReturnsNotFound_WhenStudentMissing()
        {
            var id = ObjectId.GenerateNewId().ToString();
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns((Student?)null);

            var controller = CreateController(mockSvc);
            var result = controller.Delete(id);

            Assert.IsType<NotFoundObjectResult>(result.Result);
            mockSvc.Verify(s => s.Remove(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void Delete_ReturnsBadRequest_WhenIdInvalid()
        {
            var id = "invalid-id";
            var mockSvc = new Mock<IStudentServices>();

            var controller = CreateController(mockSvc);
            var result = controller.Delete(id);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Contains("Invalid student id format", badRequest.Value?.ToString() ?? "");
        }
    }
}

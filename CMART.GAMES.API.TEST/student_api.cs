using System.Collections.Generic;
using CMART.GAMES.API.Controllers;
using CMART.GAMES.CORE;
using CMART.GAMES.SERVICE;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Microsoft.Extensions.Logging;

namespace CMART.GAMES.API.TEST
{
    public class StudentControllerTests
    {
        private static Student SampleStudent(string id = "1") =>
            new Student { Id = id, Name = "Alice", Age = 21, Isgraduated = false, Gender = "F", Courses = new[] { "Math" } };

        private StudentController CreateController(Mock<IStudentServices> mockSvc)
        {
            var mockLogger = new Mock<ILogger<StudentController>>();
            return new StudentController(mockSvc.Object, mockLogger.Object);
        }

        [Fact]
        public void Get_ReturnsListOfStudents()
        {
            var students = new List<Student> { SampleStudent("1"), SampleStudent("2") };
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get()).Returns(students);

            var controller = CreateController(mockSvc);
            var result = controller.Get();

            Assert.IsType<ActionResult<List<Student>>>(result);
            var returned = Assert.IsType<List<Student>>(result.Value);
            Assert.Equal(2, returned.Count);
        }

        [Fact]
        public void Get_ById_ReturnsNotFound_WhenMissing()
        {
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get("missing")).Returns((Student?)null);

            var controller = CreateController(mockSvc);
            var action = controller.Get("missing");

            Assert.IsType<ActionResult<Student>>(action);
            Assert.IsType<NotFoundObjectResult>(action.Result);
        }

        [Fact]
        public void Get_ById_ReturnsStudent_WhenFound()
        {
            var student = SampleStudent("42");
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get("42")).Returns(student);

            var controller = CreateController(mockSvc);
            var action = controller.Get("42");

            Assert.Null(action.Result);
            Assert.Equal(student, action.Value);
        }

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

    

        [Fact]
        public void Put_ReturnsNotFound_WhenStudentMissing()
        {
            var id = "missing";
            var student = SampleStudent(id);
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns((Student?)null);

            var controller = CreateController(mockSvc);
            var result = controller.Put(id, student);

            Assert.IsType<NotFoundObjectResult>(result.Result);
            mockSvc.Verify(s => s.Update(It.IsAny<string>(), It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public void Delete_ReturnsOk_WhenStudentExists()
        {
            var id = "7";
            var student = SampleStudent(id);
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns(student);

            var controller = CreateController(mockSvc);
            var result = controller.Delete(id);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Contains(id, ok.Value?.ToString() ?? string.Empty);
            mockSvc.Verify(s => s.Remove(id), Times.Once);
        }

        [Fact]
        public void Delete_ReturnsNotFound_WhenStudentMissing()
        {
            var id = "missing";
            var mockSvc = new Mock<IStudentServices>();
            mockSvc.Setup(s => s.Get(id)).Returns((Student?)null);

            var controller = CreateController(mockSvc);
            var result = controller.Delete(id);

            Assert.IsType<NotFoundObjectResult>(result.Result);
            mockSvc.Verify(s => s.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}

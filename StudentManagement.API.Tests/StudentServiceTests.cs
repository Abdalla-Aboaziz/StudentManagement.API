using StudentManagement.API.Models;
using StudentManagement.API.Services;

namespace StudentManagement.API.Tests;

public sealed class StudentServiceTests
{
    [Fact]
    public void GetAll_ReturnsExistingStudents()
    {
        var service = new StudentService();

        var students = service.GetAll();

        Assert.NotEmpty(students);
        Assert.Contains(students, student => student.Id == 1);
        Assert.Contains(students, student => student.Id == 2);
    }

    [Fact]
    public void GetById_WithExistingId_ReturnsStudent()
    {
        var service = new StudentService();

        var student = service.GetById(1);

        Assert.NotNull(student);
        Assert.Equal("Anil", student.Name);
    }

    [Fact]
    public void GetById_WithUnknownId_ReturnsNull()
    {
        var service = new StudentService();

        var student = service.GetById(-1);

        Assert.Null(student);
    }

    [Fact]
    public void Add_WithNewStudent_AssignsIdAndStoresStudent()
    {
        var service = new StudentService();
        var student = new Student
        {
            Name = "Test Student",
            Email = "test@example.com",
            Course = "Testing"
        };

        var created = service.Add(student);

        Assert.True(created.Id > 0);
        Assert.Same(student, created);
        Assert.Contains(service.GetAll(), item => item.Id == created.Id && item.Name == "Test Student");
    }
}

using Moq;
using StudentManagement.API.Services;
using StudentManagement.Core.DTOs;
using StudentManagement.Core.Interfaces;
using StudentManagement.Core.Models;

namespace StudentManagement.Tests;

public class StudentServiceTests
{
    private readonly Mock<IStudentRepository> _repoMock = new();
    private readonly StudentService _service;

    public StudentServiceTests() => _service = new StudentService(_repoMock.Object);

    [Fact]
    public async Task GetAllAsync_ReturnsAllStudents()
    {
        var students = new List<Student> { new() { Id = 1, Name = "Alice" } };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(students);

        var result = await _service.GetAllAsync();

        Assert.Single(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsStudent_WhenExists()
    {
        var student = new Student { Id = 1, Name = "Alice" };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Alice", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Student?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_ReturnsCreatedStudent()
    {
        var dto = new StudentDto { Name = "Bob", Email = "bob@test.com", Age = 20, Course = "CS" };
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Student>()))
                 .ReturnsAsync((Student s) => { s.Id = 2; return s; });

        var result = await _service.AddAsync(dto);

        Assert.Equal("Bob", result.Name);
        Assert.Equal(2, result.Id);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedStudent_WhenExists()
    {
        var dto = new StudentDto { Name = "Updated", Email = "u@test.com", Age = 22, Course = "IT" };
        var updated = new Student { Id = 1, Name = "Updated", Email = "u@test.com", Age = 22, Course = "IT" };
        _repoMock.Setup(r => r.UpdateAsync(1, It.IsAny<Student>())).ReturnsAsync(updated);

        var result = await _service.UpdateAsync(1, dto);

        Assert.NotNull(result);
        Assert.Equal("Updated", result!.Name);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenNotFound()
    {
        _repoMock.Setup(r => r.UpdateAsync(99, It.IsAny<Student>())).ReturnsAsync((Student?)null);

        var result = await _service.UpdateAsync(99, new StudentDto());

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_WhenDeleted()
    {
        _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _repoMock.Setup(r => r.DeleteAsync(99)).ReturnsAsync(false);

        var result = await _service.DeleteAsync(99);

        Assert.False(result);
    }
}

using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentManagement.API.Controllers;
using StudentManagement.Core.DTOs;
using StudentManagement.Core.Interfaces;
using StudentManagement.Core.Models;

namespace StudentManagement.Tests;

public class StudentsControllerTests
{
    private readonly Mock<IStudentService> _serviceMock = new();
    private readonly StudentsController _controller;

    public StudentsControllerTests() => _controller = new StudentsController(_serviceMock.Object);

    [Fact]
    public async Task GetAll_ReturnsOkWithStudents()
    {
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync([new Student { Id = 1 }]);

        var result = await _controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(new Student { Id = 1 });

        var result = await _controller.GetById(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenMissing()
    {
        _serviceMock.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((Student?)null);

        var result = await _controller.GetById(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction()
    {
        var dto = new StudentDto { Name = "Alice", Email = "a@test.com", Age = 21, Course = "CS" };
        _serviceMock.Setup(s => s.AddAsync(dto)).ReturnsAsync(new Student { Id = 1, Name = "Alice" });

        var result = await _controller.Create(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(_controller.GetById), created.ActionName);
    }

    [Fact]
    public async Task Update_ReturnsOk_WhenFound()
    {
        var dto = new StudentDto { Name = "Bob", Email = "b@test.com", Age = 22, Course = "IT" };
        _serviceMock.Setup(s => s.UpdateAsync(1, dto)).ReturnsAsync(new Student { Id = 1, Name = "Bob" });

        var result = await _controller.Update(1, dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenMissing()
    {
        _serviceMock.Setup(s => s.UpdateAsync(99, It.IsAny<StudentDto>())).ReturnsAsync((Student?)null);

        var result = await _controller.Update(99, new StudentDto());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenDeleted()
    {
        _serviceMock.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenMissing()
    {
        _serviceMock.Setup(s => s.DeleteAsync(99)).ReturnsAsync(false);

        var result = await _controller.Delete(99);

        Assert.IsType<NotFoundResult>(result);
    }
}

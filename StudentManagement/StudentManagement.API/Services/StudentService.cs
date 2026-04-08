using StudentManagement.Core.DTOs;
using StudentManagement.Core.Interfaces;
using StudentManagement.Core.Models;

namespace StudentManagement.API.Services;

public class StudentService(IStudentRepository repo) : IStudentService
{
    public Task<IEnumerable<Student>> GetAllAsync() => repo.GetAllAsync();

    public Task<Student?> GetByIdAsync(int id) => repo.GetByIdAsync(id);

    public Task<Student> AddAsync(StudentDto dto) =>
        repo.AddAsync(new Student
        {
            Name = dto.Name,
            Email = dto.Email,
            Age = dto.Age,
            Course = dto.Course
        });

    public Task<Student?> UpdateAsync(int id, StudentDto dto) =>
        repo.UpdateAsync(id, new Student
        {
            Name = dto.Name,
            Email = dto.Email,
            Age = dto.Age,
            Course = dto.Course
        });

    public Task<bool> DeleteAsync(int id) => repo.DeleteAsync(id);
}

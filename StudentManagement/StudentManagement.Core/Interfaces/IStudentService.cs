using StudentManagement.Core.DTOs;
using StudentManagement.Core.Models;

namespace StudentManagement.Core.Interfaces;

public interface IStudentService
{
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<Student> AddAsync(StudentDto dto);
    Task<Student?> UpdateAsync(int id, StudentDto dto);
    Task<bool> DeleteAsync(int id);
}

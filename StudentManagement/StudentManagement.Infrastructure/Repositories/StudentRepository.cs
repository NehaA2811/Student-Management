using Microsoft.EntityFrameworkCore;
using StudentManagement.Core.Interfaces;
using StudentManagement.Core.Models;
using StudentManagement.Infrastructure.Data;

namespace StudentManagement.Infrastructure.Repositories;

public class StudentRepository(AppDbContext db) : IStudentRepository
{
    public async Task<IEnumerable<Student>> GetAllAsync() =>
        await db.Students.ToListAsync();

    public async Task<Student?> GetByIdAsync(int id) =>
        await db.Students.FindAsync(id);

    public async Task<Student> AddAsync(Student student)
    {
        db.Students.Add(student);
        await db.SaveChangesAsync();
        return student;
    }

    public async Task<Student?> UpdateAsync(int id, Student student)
    {
        var existing = await db.Students.FindAsync(id);
        if (existing is null) return null;

        existing.Name = student.Name;
        existing.Email = student.Email;
        existing.Age = student.Age;
        existing.Course = student.Course;
        await db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null) return false;

        db.Students.Remove(student);
        await db.SaveChangesAsync();
        return true;
    }
}

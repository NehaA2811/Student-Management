using Microsoft.EntityFrameworkCore;
using StudentManagement.Core.Models;

namespace StudentManagement.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
}

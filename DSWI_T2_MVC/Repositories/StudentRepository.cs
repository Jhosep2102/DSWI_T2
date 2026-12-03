using DSWI_T2_MVC.Data;
using DSWI_T2_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_MVC.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly DswiT2DbContext _context;

    public StudentRepository(DswiT2DbContext context)
    {
        _context = context;
    }

    public async Task<List<Student>> GetAllWithCoursesAsync()
    {
        return await _context.Students
            .Include(s => s.StudentCourses)
            .ThenInclude(sc => sc.Course)
            .AsNoTracking()
            .OrderByDescending(s => s.StudentId)
            .ToListAsync();
    }

    public async Task<List<Course>> GetAllCoursesAsync()
    {
        return await _context.Courses
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task RegisterStudentWithCoursesAsync(Student student, IEnumerable<int> courseIds)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var distinctCourseIds = courseIds.Distinct().ToList();
            if (distinctCourseIds.Count > 0)
            {
                var studentCourses = distinctCourseIds.Select(courseId => new StudentCourse
                {
                    StudentId = student.StudentId,
                    CourseId = courseId,
                    EnrolledAt = DateTime.Now
                });

                _context.StudentCourses.AddRange(studentCourses);
                await _context.SaveChangesAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}

using DSWI_T2_MVC.Models;

namespace DSWI_T2_MVC.Repositories;

public interface IStudentRepository
{
    Task<List<Student>> GetAllWithCoursesAsync();
    Task<List<Course>> GetAllCoursesAsync();
    Task RegisterStudentWithCoursesAsync(Student student, IEnumerable<int> courseIds);
}

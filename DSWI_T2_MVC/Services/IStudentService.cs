using DSWI_T2_MVC.Models;
using DSWI_T2_MVC.ViewModels;

namespace DSWI_T2_MVC.Services;

public interface IStudentService
{
    Task<List<Student>> GetStudentsWithCoursesAsync();
    Task<List<Course>> GetAvailableCoursesAsync();
    Task RegisterStudentAsync(StudentCreateViewModel model);
}

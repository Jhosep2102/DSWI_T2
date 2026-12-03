using DSWI_T2_MVC.Models;
using DSWI_T2_MVC.Repositories;
using DSWI_T2_MVC.ViewModels;

namespace DSWI_T2_MVC.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public Task<List<Student>> GetStudentsWithCoursesAsync()
    {
        return _studentRepository.GetAllWithCoursesAsync();
    }

    public Task<List<Course>> GetAvailableCoursesAsync()
    {
        return _studentRepository.GetAllCoursesAsync();
    }

    public async Task RegisterStudentAsync(StudentCreateViewModel model)
    {
        var nameParts = model.Name.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var firstName = nameParts.Length > 0 ? nameParts[0] : string.Empty;
        var lastName = nameParts.Length > 1 ? nameParts[1] : string.Empty;

        var student = new Student
        {
            FirstName = firstName,
            LastName = lastName,
            Email = model.Email.Trim(),
            EnrollmentDate = DateOnly.FromDateTime(DateTime.Today),
            IsActive = true
        };

        await _studentRepository.RegisterStudentWithCoursesAsync(student, model.SelectedCourseIds);
    }
}

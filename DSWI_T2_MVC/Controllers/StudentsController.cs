using DSWI_T2_MVC.Services;
using DSWI_T2_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_MVC.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<IActionResult> Index()
    {
        var students = await _studentService.GetStudentsWithCoursesAsync();
        return View(students);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new StudentCreateViewModel
        {
            AvailableCourses = await _studentService.GetAvailableCoursesAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableCourses = await _studentService.GetAvailableCoursesAsync();
            return View(model);
        }

        try
        {
            await _studentService.RegisterStudentAsync(model);
            TempData["SuccessMessage"] = "Estudiante registrado correctamente con sus cursos seleccionados.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex)
        {
            var innerMessage = ex.InnerException?.Message ?? string.Empty;
            var errorMessage = innerMessage.Contains("UQ_Students_Email", StringComparison.OrdinalIgnoreCase) ||
                               innerMessage.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase)
                ? "No se pudo completar el registro: el correo electrónico ya se encuentra registrado."
                : "Ocurrió un error al guardar los datos del estudiante en la base de datos.";

            ModelState.AddModelError(string.Empty, errorMessage);
            TempData["ErrorMessage"] = errorMessage;
        }
        catch (Exception)
        {
            const string errorMessage = "Ocurrió un error inesperado al registrar al estudiante.";
            ModelState.AddModelError(string.Empty, errorMessage);
            TempData["ErrorMessage"] = errorMessage;
        }

        model.AvailableCourses = await _studentService.GetAvailableCoursesAsync();
        return View(model);
    }
}

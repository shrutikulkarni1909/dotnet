
using Microsoft.AspNetCore.Mvc;
using StudentPortal.Models;
using StudentPortal.Services;

namespace StudentPortal.Controllers;

public class AuthController : Controller
{
    private readonly IStudentService _studentService;

    public AuthController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        bool isRegistered = await _studentService.RegisterStudent(model);
        if (isRegistered)
        {
            return RedirectToAction("Login");
        }
        else
        {
            ViewBag.Error = "Username already registered.";
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        var student = await _studentService.LoginStudent(model);
        if (student == null)
        {
            ViewBag.Error = "Invalid Username or password.";
            return View(model);
        }
        return RedirectToAction("Dashboard");
    }

    [HttpGet]
    public IActionResult Dashboard()
    {
        return View();
    }
}


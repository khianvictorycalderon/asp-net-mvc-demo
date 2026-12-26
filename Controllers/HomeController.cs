using Microsoft.AspNetCore.Mvc;
using asp_net_mvc_demo.Models;
using asp_net_mvc_demo.ViewModels;

namespace asp_net_mvc_demo.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {

        var students = new List<Student>
        {
            new Student { Id = 1, FirstName = "John", LastName = "Doe" },
            new Student { Id = 2, FirstName = "Jake", LastName = "Doe" },
            new Student { Id = 3, FirstName = "Jane", LastName = "Doe" },
        };

        var teacher = new Teacher { Id = 1, FirstName = "Blake", LastName = "Doe "};

        var viewModel = new HomeViewModel
        {
            Students = students,
            Teacher = teacher
        };

        return View(viewModel);
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Terms()
    {
        return View();
    }
}

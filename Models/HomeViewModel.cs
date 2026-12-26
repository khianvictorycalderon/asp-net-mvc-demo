using asp_net_mvc_demo.Models;

namespace asp_net_mvc_demo.ViewModels;

public class HomeViewModel
{
    public List<Student> Students { get; set; } = new();
    public Teacher? Teacher { get; set; }
}
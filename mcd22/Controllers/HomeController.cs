using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    private readonly OrderService _service;

    public HomeController(OrderService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        return View(_service);
    }

    public IActionResult NewNormal()
    {
        _service.AddOrder("NORMAL");
        return RedirectToAction("Index");
    }

    public IActionResult NewVIP()
    {
        _service.AddOrder("VIP");
        return RedirectToAction("Index");
    }

    public IActionResult AddBot()
    {
        _service.AddBot();
        return RedirectToAction("Index");
    }

    public IActionResult RemoveBot()
    {
        _service.RemoveBot();
        return RedirectToAction("Index");
    }
}
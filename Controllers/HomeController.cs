using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using miniStore.Models;

namespace miniStore.Controllers;

public class HomeController : Controller
{
    private static dynamic[] _categories =
    {
        new { Id = 0, Name = "أدوات الكتابة", Icon = "fa-solid fa-pen-nib" },
        new { Id = 1, Name = "الحقائب المدرسية", Icon = "fa-solid fa-bag-shopping" },
        new { Id = 2, Name = "الدفاتر والكتب", Icon = "fas fa-book-open" }
    };

    private static dynamic[] _products =
    {
        new { CategoryId = 0, Name = "قلم رصاص", Price = 2, Description = "قلم رصاص خشبي عالي الجودة", Image = "73169.jpg" },
        new { CategoryId = 0, Name = "قلم تحديد", Price = 9, Description = "أقلام تحديد عالية الجودة", Image = "highlater.jpg" },
        new { CategoryId = 0, Name = "أقلام ملونة", Price = 35, Description = "مجموعة أقلام ملونة مكونة من 12 لون", Image = "images1.jpg" },
        new { CategoryId = 1, Name = "حقيبة مدرسية", Price = 120, Description = "حقيبة مدرسية مريحة بحزام مبطن", Image = "bag.jpg" },
        new { CategoryId = 1, Name = "حقيبة كتف", Price = 90, Description = "حقيبة كتف خفيفة ومناسبة للاستخدام اليومي", Image = "shoulder-bag.jpg" },
        new { CategoryId = 1, Name = "لنش بوكس", Price = 45, Description = "لنش بوكس عازل للحرارة يحافظ على الطعام طازج", Image = "lunchbox.jpg" },

        new { CategoryId = 2, Name = "دفتر ملاحظات", Price = 15, Description = "دفتر 100 ورقة مناسب لجميع المواد", Image = "notebook.jpg" },
        new { CategoryId = 2, Name = "دفتر رسم", Price = 20, Description = "دفتر رسم بورق سميك مناسب للألوان", Image = "sketchbook.jpg" }
    };

    public IActionResult Index()
    {
        ViewBag.CategoriesList = _categories;
        return View();
    }

    [Route("list")]
    public IActionResult Products(int id)
    {
        var filtered = _products.Where(p => p.CategoryId == id).ToList();
        ViewBag.Filtered = filtered;
        return View();
    }

    public IActionResult Details(string name)
    {
        var product = _products.FirstOrDefault(p => p.Name == name);
        ViewBag.Products = product;
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult Contact()
{
    return View();
}

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

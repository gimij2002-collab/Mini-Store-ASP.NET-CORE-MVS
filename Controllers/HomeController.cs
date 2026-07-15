using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using mini_store.Models;
using mini_store.Data;

namespace mini_store.Controllers;

public class HomeController : Controller
{

private static dynamic[] _categories =
{
new { Id = 0, Name = "إلكترونيات", Icon = "fa-solid fa-bolt-lightning" },
new { Id = 1, Name = "ملابس", Icon = "fa-solid fa-shirt" },
new { Id = 2, Name = "كتب", Icon = "fas fa-book-open" }
}; 


private static dynamic[] _products =
{
new { CategoryId = 0, Name = "هاتف ذكي", Price = 2500, Description = "هاتف ذكي", Image = "phone.jpg" },
new { CategoryId = 0, Name = "لابتوب", Price = 4500, Description = "حاسب مخصص للمطورين  ", Image = "laptop.jpg"},
new { CategoryId = 1, Name = " قميص", Price = 150, Description = " قميص صيفي ", Image = "shirt.jpg" },
new { CategoryId = 2, Name = "كتاب برمجة", Price = 90, Description = "دليل شامل لأساسيات الرمجة", Image = "book.jpg" }
};


    public IActionResult Index()
    {


        Response.Cookies.Append("User", "Ghada"); //تخزين اسم المستخدم في ملف تعريف الارتباط (Cookie)
        
        ViewBag.CategoriesList = _categories; //تعريف مصفوفة الكاتيقوري 
        return View(_categories);
    }


 [Route("list")]
    public IActionResult Products(int id) //انشاء دالة لتصفية المنتجات حسب الفئة
    {
        var filtered=_products.Where(p=> p.CategoryId==id).ToList();
         ViewBag.Filtered=filtered;
        return View();
    }


public IActionResult Details(string name) //دالة لعرض تفاصيل منتج حسب الاسم
{
    var product = _products.FirstOrDefault( p => p.Name == name);

    if (product == null)
    {
        return NotFound();
    }

    ViewBag.Product = product;

    return View();
}

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

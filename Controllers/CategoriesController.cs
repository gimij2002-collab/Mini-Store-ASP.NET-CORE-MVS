using Microsoft.AspNetCore.Mvc;
using mini_store.Models;
using mini_store.Data;

namespace mini_store.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext cn )
        {
            _context=cn;
        }

        public IActionResult Index()
        {
            HttpContext.Session.SetString("UserName", "Ghada"); //تخزين اسم المستخدم في الجلسة (Session)
            HttpContext.Session.SetInt32("UserId", 105); //تخزين معرف المستخدم في الجلسة (Session)


            CookieOptions options = new CookieOptions();
            options.Expires = DateTime.Now.AddDays(7); // تعيين مدة صلاحية الكوكيز لمدة 7 أيام
            Response.Cookies.Append("User", "Mohammed", options); // تعيين قيمة الكوكيز

            var categories=_context.categories.ToList();
            return View(categories);
        }
        

        [HttpPost]
        public IActionResult Create(Categories categories)
        {
            _context.categories.Add(categories);

            _context.SaveChanges();

            return RedirectToAction("Index");

        }
    }
}
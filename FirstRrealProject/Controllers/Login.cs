using FirstRrealProject.Data;
using FirstRrealProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstRrealProject.Controllers
{
    public class Login : Controller
    {
        private readonly MyDbcontext _myDbcontext;
        public Login(MyDbcontext myDbcontext)
        {
            _myDbcontext = myDbcontext;
        }
        [HttpGet]
        public IActionResult Longin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Longin(User ss  )
        {
            if(!ModelState.IsValid)
                return View(ss);
            var CheckUser = _myDbcontext.users.FirstOrDefault(U => U.Name==ss.Name&&U.Password==ss.Password);
            if (CheckUser!=null)
            {
                return RedirectToAction("Index","Home");
            }
            else
            {
                //  ViewBag.Error="User not found !";
                TempData["Error"] = "User not found! حاول تسجيل حساب جديد.";

                return View("RegisterPrompt");
            }
        }

        [HttpGet]
        public IActionResult Register(string username)
        {
            var model = new User { Name = username };
            return View(model);
        }

        [HttpPost]
        public IActionResult Register(User model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _myDbcontext.users.Add(model);
            _myDbcontext.SaveChanges();
            return RedirectToAction("Longin");
        }

    }
}

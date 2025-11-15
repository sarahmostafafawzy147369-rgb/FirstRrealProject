using FirstRrealProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstRrealProject.Controllers
{
    public class UsersController1 : Controller
    {
        
        private readonly MyDbcontext _context;
        public UsersController1(MyDbcontext myDbcontext)
        {
            _context = myDbcontext;
        }
        public IActionResult Users()
        {
            var data = _context.users.ToList(); // أو أي مصدر بيانات

            return View(data);
        }

    }
}

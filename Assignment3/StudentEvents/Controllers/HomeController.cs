using Microsoft.AspNetCore.Mvc;
using StudentEvents.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using StudentEvents.Data;

namespace StudentEvents.Controllers
{
    public class HomeController : Controller
    {

        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }


        
        public async Task<IActionResult> Index()
        {
            
            if (HttpContext.Session.GetString("id") == null)
            {
                SetSession("id", Guid.NewGuid().ToString());
            }

           
            if (User.Identity.IsAuthenticated)
            {
                
                SetCookies("userName", User.Identity.Name);
                SetSession("username", User.Identity.Name);
            }
            else
            {
                
                SetCookies("userName", "guest");
                SetSession("username", "guest");
            }

            
            SetCookies("browserName", Request.Headers["User-Agent"].ToString());

           
            string? nickname = HttpContext.Session.GetString("nickname");
            if (nickname != null && nickname != "")
            {
                ViewBag.welcomeName = nickname;
            }
            else
            {
                ViewBag.welcomeName = HttpContext.Session.GetString("username");
            }

            
            ViewBag.lastVisit = Request.Cookies["lastVisit"];
            ViewBag.favoriteCategory = Request.Cookies["favoriteCategory"];

            
            SetCookies("lastVisit", DateTime.Now.ToString());

            return View(await _context.Event.ToListAsync());
        }

        
        private IActionResult SetCookies(string cookieName, string cookieValue)
        {
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(15), 
                HttpOnly = true,                   
                Secure = true,                      
                SameSite = SameSiteMode.Strict     
            };
            Response.Cookies.Append(cookieName, cookieValue, options);
            return Ok("Cookies has been set.");
        }

        
        private IActionResult SetSession(string key, string value)
        {
            HttpContext.Session.SetString(key, value);
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

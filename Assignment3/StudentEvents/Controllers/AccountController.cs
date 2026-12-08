using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentEvents.Data;
using StudentEvents.Models;

namespace StudentEvents.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await LoadAccountPage());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SavePreferences(string? Nickname, string? FavoriteCategory)
        {
           
            if (FavoriteCategory == null || FavoriteCategory == "")
            {
                ViewBag.formMessage = "Please choose your favorite event category.";
                return View("Index", await LoadAccountPage());
            }

            if (Nickname != null && Nickname.Length > 20)
            {
                ViewBag.formMessage = "Your nickname must be 20 characters or less.";
                return View("Index", await LoadAccountPage());
            }

            
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(15), 
                HttpOnly = true,                    
                Secure = true,                     
                SameSite = SameSiteMode.Strict     
            };
            Response.Cookies.Append("favoriteCategory", FavoriteCategory, options);

            if (Nickname == null)
            {
                Nickname = "";
            }
            HttpContext.Session.SetString("nickname", Nickname);
            HttpContext.Session.SetString("favoriteCategory", FavoriteCategory);

            return RedirectToAction("Index");
        }

        
        private async Task<List<Event>> LoadAccountPage()
        {
            
            ViewBag.sessionId = HttpContext.Session.GetString("id");
            ViewBag.sessionUserName = HttpContext.Session.GetString("username");
            ViewBag.sessionNickname = HttpContext.Session.GetString("nickname");
            ViewBag.sessionCategory = HttpContext.Session.GetString("favoriteCategory");

           
            string? favoriteCategory = Request.Cookies["favoriteCategory"];
            ViewBag.favoriteCategory = favoriteCategory;

            
            List<Event> allEvents = await _context.Event.ToListAsync();
            List<string> categories = new List<string>();
            foreach (Event item in allEvents)
            {
                if (!categories.Contains(item.Category))
                {
                    categories.Add(item.Category);
                }
            }
            ViewBag.categories = categories;

          
            if (favoriteCategory == null)
            {
                return new List<Event>();
            }

            return await _context.Event
                .Where(e => e.Category == favoriteCategory)
                .ToListAsync();
        }
    }
}

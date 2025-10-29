using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SocialLink.Presentation.WebApp.Controllers
{
    public class FriendshipController : Controller
    {
        // GET: FriendshipController
        public ActionResult Index()
        {
            return View();
        }

        // GET: FriendshipController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: FriendshipController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: FriendshipController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FriendshipController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: FriendshipController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FriendshipController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: FriendshipController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

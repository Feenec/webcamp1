using Microsoft.AspNetCore.Mvc;
using webcamp.Models;
using webcamp.Models.Data;

namespace webcamp.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly Db _db;

        public RegistrationController(Db db)
        {
            _db = db;
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Registration model)
        {
            _db.Registrations.Add(model);
            _db.SaveChanges();

            return RedirectToAction("List");
        }

        public IActionResult List()
        {
            if (HttpContext.Session.GetString("admin") != "true")
            {
                return RedirectToAction("Login");
            }

            var data = _db.Registrations.ToList();
            return View(data);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string password)
        {
            if (password == "1234")
            {
                HttpContext.Session.SetString("admin", "true");
                return RedirectToAction("List");
            }

            return Content("密碼錯誤");
        }

        public IActionResult Delete(int id)
        {
            var data = _db.Registrations.Find(id);

            if (data != null)
            {
                _db.Registrations.Remove(data);
                _db.SaveChanges();
            }

            return RedirectToAction("List");
        }

        public IActionResult Edit(int id)
        {
            var data = _db.Registrations.Find(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(Registration model)
        {
            var data = _db.Registrations.Find(model.Id);

            if (data != null)
            {
                data.Name = model.Name;
                data.Department = model.Department;
                data.Phone = model.Phone;
                data.Email = model.Email;
                data.FoodPreference = model.FoodPreference;

                _db.SaveChanges();
            }

            return RedirectToAction("List");
        }

    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
using Restaurant.Models.Repositores;

namespace Restaurant.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]

    public class MasterWorkingHoursController : Controller
    {
        public IRepository<MasterWorkingHours> MasterWorkingHours { get; }

        public MasterWorkingHoursController(IRepository<MasterWorkingHours> _MasterWorkingHours)
        {
            MasterWorkingHours = _MasterWorkingHours;
        }
        // GET: MasterWorkingHoursController
        public ActionResult Index(int id, int DeleteId)
        {
            if (DeleteId > 0)
            {
                MasterWorkingHours.Delete(DeleteId, null);
            }

            return View(MasterWorkingHours.ViewAdmin());
        }
        public ActionResult Active(int id)
        {
            MasterWorkingHours.Active(id);
            return RedirectToAction("Index");
        }

        // GET: MasterWorkingHoursController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MasterWorkingHoursController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterWorkingHoursController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterWorkingHours collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                MasterWorkingHours.Add(collection);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterWorkingHoursController/Edit/5
        public ActionResult Edit(int id)
        {
            MasterWorkingHours data= MasterWorkingHours.Find(id);
            return View(data);
        }

        // POST: MasterWorkingHoursController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterWorkingHours collection)
        {
            try
            {
                MasterWorkingHours.Update(id, collection);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterWorkingHoursController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MasterWorkingHoursController/Delete/5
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

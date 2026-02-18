using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
using Restaurant.Models.Repositores;

namespace Restaurant.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class MasterCategoryMenuController : Controller
    {
        public IRepository<MasterCategoryMenu> MasterCategoryMenu { get; }
        public IRepository<MasterMenu> MasterMenu { get; }

        public MasterCategoryMenuController(IRepository<MasterCategoryMenu> _MasterCategoryMenu, IRepository<MasterMenu> _MasterMenu)
        {
            MasterCategoryMenu = _MasterCategoryMenu;
            MasterMenu = _MasterMenu;
        }
        // GET: MasterCategoryMenuController
        public ActionResult Index(int DeleteId)
        {
            if (DeleteId > 0)
            {
                MasterCategoryMenu.Delete(DeleteId, null);
            }
            return View(MasterCategoryMenu.ViewAdmin());
        }

        public ActionResult Active(int id)
        {
            MasterCategoryMenu.Active(id);
            return RedirectToAction(nameof(Index));
        }


        // GET:
        // Controller/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MasterSponserController/Create
        public ActionResult Create()
        {
            //ViewBag.MasterMenuId = MasterMenu.ViewAdmin();
            return View();
        }

        // POST: MasterSponserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterCategoryMenu collection)
        {
            try
            {
                //ViewBag.MasterMenuId = MasterMenu.ViewAdmin();

                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                //when i but this code ..when i create new item ..it give me error ..so i coment it


                MasterCategoryMenu.Add(collection);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterSponserController/Edit/5
        public ActionResult Edit(int id)
        {
            //ViewBag.MasterMenuId = MasterMenu.ViewAdmin();
            MasterCategoryMenu data = MasterCategoryMenu.Find(id);
            return View(data);
        }

        // POST: MasterSponserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterCategoryMenu collection)
        {
            try
            {
                MasterCategoryMenu.Update(id, collection);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterSponserController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MasterSponserController/Delete/5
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

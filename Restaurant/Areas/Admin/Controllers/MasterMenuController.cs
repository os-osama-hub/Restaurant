using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Data;
using Restaurant.Models;
using Restaurant.Models.Repositores;

namespace Restaurant.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]

    public class MasterMenuController : Controller
    {
        public IRepository<MasterMenu> MasterMenu { get; }


        public MasterMenuController(IRepository<MasterMenu> _MasterMenu  )
        {
            MasterMenu = _MasterMenu;
            
        }
        // GET: MasterMenuController
        public ActionResult Index(int id,int DeleteId)
        {
            if (DeleteId > 0)
            {
                MasterMenu.Delete(DeleteId, null);
            }
            
            return View(MasterMenu.ViewAdmin());
        }
        public ActionResult Active(int id)
        {            
            MasterMenu.Active(id);
            return RedirectToAction("Index");
        }

        // GET: MasterMenuController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MasterMenuController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterMenuController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterMenu collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }

                MasterMenu.Add(collection);

 
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterMenuController/Edit/5
        public ActionResult Edit(int id)
        {
            MasterMenu data = MasterMenu.Find(id);

            return View(data);
        }

        // POST: MasterMenuController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterMenu collection)
        {
            try
            {
                MasterMenu.Update(id, collection);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterMenuController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MasterMenuController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, MasterMenu collection)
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

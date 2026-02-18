using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Areas.Admin.ViewModels;
using Restaurant.Models;
using Restaurant.Models.Repositores;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace Restaurant.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize]
    public class MasterItemMenuController : Controller
    {
        public IRepository<MasterItemMenu> MasterItemMenu { get; }
        public IRepository<MasterCategoryMenu> MasterCategoryMenu { get; }
        public IHostingEnvironment Host { get; }

        public MasterItemMenuController(IRepository<MasterItemMenu> _MasterItemMenu, IRepository<MasterCategoryMenu> _MasterCategoryMenu, IHostingEnvironment _Host)
        {
            MasterItemMenu = _MasterItemMenu;
            MasterCategoryMenu = _MasterCategoryMenu;
            Host = _Host;
        }
        // GET: MasterItemMenuController
        public ActionResult Index(int DeleteId)
        {

            if (DeleteId > 0)
            {
                MasterItemMenu.Delete(DeleteId, null);
            }
            return View(MasterItemMenu.ViewAdmin());
        }

  
        public ActionResult Active(int id)
        {
            MasterItemMenu.Active(id);
            return RedirectToAction("Index");
        }

        // GET: MasterItemMenuController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MasterItemMenuController/Create
        public ActionResult Create()
        {
            ViewBag.MasterCategoryMenuId = MasterCategoryMenu.ViewAdmin();
            return View();
        }

        // POST: MasterItemMenuController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterItemMenuModel collection)
        {
            try
            {
                //ViewBag.MasterCategoryMenuId = MasterCategoryMenu.ViewAdmin();
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                //when i but this code ..when i create new item ..it give me error ..so i coment it

                string ImageName = UploadImage(collection.File);
                var data = new MasterItemMenu
                {
                    MasterCategoryMenuId = collection.MasterCategoryMenuId,
                    MasterItemMenuTitle = collection.MasterItemMenuTitle,
                    MasterItemMenuBreef = collection.MasterItemMenuBreef,
                    MasterItemMenuDesc = collection.MasterItemMenuDesc,
                    MasterItemMenuPrice = collection.MasterItemMenuPrice,
                    MasterItemMenuDate = collection.MasterItemMenuDate,
                    MasterItemMenuCategories = collection.MasterItemMenuCategories,

                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    MasterItemMenuImageUrl = ImageName,
                };



                MasterItemMenu.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterItemMenuController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.MasterCategoryMenuId = MasterCategoryMenu.ViewAdmin();
            var data = MasterItemMenu.Find(id);
            var data2 = new MasterItemMenuModel
            {
                MasterItemMenuId = data.MasterItemMenuId,
                MasterItemMenuBreef = data.MasterItemMenuBreef,
                MasterItemMenuDate = data.MasterItemMenuDate,
                MasterItemMenuDesc = data.MasterItemMenuDesc,
                MasterItemMenuPrice = data.MasterItemMenuPrice,
                MasterItemMenuTitle = data.MasterItemMenuTitle,
                MasterCategoryMenuId = data.MasterCategoryMenuId,
                MasterItemMenuCategories = data.MasterItemMenuCategories,

                CreateId = data.CreateId,
                EditId = data.EditId,  
                MasterItemMenuImageUrl = data.MasterItemMenuImageUrl,
                //MasterCategoryMenu= data.MasterCategoryMenu,هاض السطر بعمل ايرور لازم تحذفه


            };
            return View(data2);
        }

      
        // POST: MasterItemMenuController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterItemMenuModel collection)
        {
            try
            {
                ViewBag.MasterCategoryMenuId = MasterCategoryMenu.ViewAdmin();
                string ImageName = collection.File != null ? UploadImage(collection.File) : collection.MasterItemMenuImageUrl;
                var data = new MasterItemMenu
                {
                    MasterCategoryMenuId = collection.MasterCategoryMenuId,
                    MasterItemMenuTitle = collection.MasterItemMenuTitle,
                    MasterItemMenuBreef = collection.MasterItemMenuBreef,
                    MasterItemMenuDesc = collection.MasterItemMenuDesc,
                    MasterItemMenuPrice = collection.MasterItemMenuPrice,
                    MasterItemMenuDate = collection.MasterItemMenuDate,
                    MasterItemMenuId = collection.MasterItemMenuId,
                    MasterItemMenuCategories = collection.MasterItemMenuCategories,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    MasterItemMenuImageUrl = ImageName,
                    // MasterCategoryMenu = collection.MasterCategoryMenu, هاض السطر بعمل ايرور لازم تحذفه


                };
                if (string.IsNullOrEmpty(ImageName))
                {
                    var oldData = MasterItemMenu.Find(id);
                    data.MasterItemMenuImageUrl = oldData.MasterItemMenuImageUrl;
                }
                MasterItemMenu.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        

        // GET: MasterItemMenuController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MasterItemMenuController/Delete/5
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


        string UploadImage(IFormFile File)
        {
            string ImageName = "";
            if (File != null)
            {
                string ImagePath = Path.Combine(Host.WebRootPath,"Admin", "ImgesAdd");
                FileInfo f = new FileInfo(File.FileName);
                ImageName = "Image" + Guid.NewGuid().ToString() + f.Extension;
                string FullPath = Path.Combine(ImagePath, ImageName);
                File.CopyTo(new FileStream(FullPath, FileMode.Create));


            }
            return ImageName;
        }
    }
}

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

    public class MasterServicesController : Controller
    {
        public IRepository<MasterServices> MasterServices { get; }
        public IHostingEnvironment Host { get; }

        public MasterServicesController(IRepository<MasterServices> _MasterServices, IHostingEnvironment _Host)
        {
            MasterServices = _MasterServices;
            Host = _Host;
        }
        // GET: MasterServicesController
        public ActionResult Index(int id, int DeleteId)
        {
            if (DeleteId > 0)
            {
                MasterServices.Delete(DeleteId, null);
            }

            return View(MasterServices.ViewAdmin());
        }
        public ActionResult Active(int id)
        {
            MasterServices.Active(id);
            return RedirectToAction("Index");
        }

        // GET: MasterServicesController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MasterServicesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterServicesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterServicesModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                string ImageName =UploadImage(collection.File) ;
                var data = new MasterServices()
                {
                    MasterServicesId = collection.MasterServicesId,
                    MasterServicesDesc= collection.MasterServicesDesc,
                    MasterServicesTitle= collection.MasterServicesTitle,
                    CreateId= collection.CreateId,
                    EditId= collection.EditId,
                    MasterServicesImage = ImageName
                };
                MasterServices.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterServicesController/Edit/5
        public ActionResult Edit(int id)
        {
            MasterServices data = MasterServices.Find(id);
            var data2= new MasterServicesModel()
            {
                MasterServicesId = data.MasterServicesId,
                MasterServicesTitle = data.MasterServicesTitle,
                MasterServicesDesc = data.MasterServicesDesc,
                CreateId = data.CreateId,
                EditId = data.EditId,
                MasterServicesImage = data.MasterServicesImage
            };
            return View(data2);
        }

        // POST: MasterServicesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterServicesModel collection)
        {
            try
            {
                string ImageName = collection.File != null ? UploadImage(collection.File) : collection.MasterServicesImage;
                var data = new MasterServices()
                {
                    MasterServicesId = collection.MasterServicesId,
                    MasterServicesDesc = collection.MasterServicesDesc,
                    MasterServicesTitle = collection.MasterServicesTitle,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    MasterServicesImage = ImageName
                };
                if (string.IsNullOrEmpty(ImageName))
                {
                    var oldData = MasterServices.Find(id);
                    data.MasterServicesImage = oldData.MasterServicesImage;
                }
                MasterServices.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterServicesController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MasterServicesController/Delete/5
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
                string ImagePath = Path.Combine(Host.WebRootPath, "Admin", "ImgesAdd");
                FileInfo f = new FileInfo(File.FileName);
                ImageName = "Image" + Guid.NewGuid().ToString() + f.Extension;
                string FullPath = Path.Combine(ImagePath, ImageName);
                File.CopyTo(new FileStream(FullPath, FileMode.Create));


            }
            return ImageName;
        }
    }
}

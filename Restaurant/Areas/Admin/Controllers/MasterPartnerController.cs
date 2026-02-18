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

    public class MasterPartnerController : Controller
    {
        public IRepository<MasterPartner> MasterPartner { get; }
        public IHostingEnvironment Host { get; }

        public MasterPartnerController(IRepository<MasterPartner> _MasterPartner,IHostingEnvironment _Host)
        {
            MasterPartner = _MasterPartner;
            Host = _Host;
        }
        // GET: MasterPartnerController
        public ActionResult Index(int id, int DeleteId)
        {
            if (DeleteId > 0)
            {
                MasterPartner.Delete(DeleteId, null);
            }

            return View(MasterPartner.ViewAdmin());
        }
        public ActionResult Active(int id)
        {
           MasterPartner.Active(id);
            return RedirectToAction("Index");
        }

        // GET: MasterPartnerController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MasterPartnerController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterPartnerController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterPartnerModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                string ImageName = UploadImage(collection.File);
                var data = new MasterPartner()
                {
                    MasterPartnerId = collection.MasterPartnerId,
                    MasterPartnerName = collection.MasterPartnerName,
                    MasterPartnerWebsiteUrl = collection.MasterPartnerWebsiteUrl,
                    CreateId= collection.CreateId,
                    EditId= collection.EditId,
                    MasterPartnerLogoImageUrl = ImageName
                };

                MasterPartner.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterPartnerController/Edit/5
        public ActionResult Edit(int id)
        {
            MasterPartner data = MasterPartner.Find(id);
            var data2 = new MasterPartnerModel()
            {
                MasterPartnerId = data.MasterPartnerId,
                MasterPartnerName = data.MasterPartnerName,
                MasterPartnerWebsiteUrl = data.MasterPartnerWebsiteUrl,
                CreateId = data.CreateId,
                EditId = data.EditId,
                MasterPartnerLogoImageUrl = data.MasterPartnerLogoImageUrl
            };
            return View(data2);
        }

        // POST: MasterPartnerController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterPartnerModel collection)
        {
            try
                
            {
                string ImageName = collection.File != null ? UploadImage(collection.File) : collection.MasterPartnerLogoImageUrl;
                var data = new MasterPartner()
                {
                    MasterPartnerId = collection.MasterPartnerId,
                    MasterPartnerName = collection.MasterPartnerName,
                    MasterPartnerWebsiteUrl = collection.MasterPartnerWebsiteUrl,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    MasterPartnerLogoImageUrl = ImageName 
                };
                if (string.IsNullOrEmpty(ImageName))
                {
                    var oldData = MasterPartner.Find(id);  
                    data.MasterPartnerLogoImageUrl = oldData.MasterPartnerLogoImageUrl;
                }
                MasterPartner.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterPartnerController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MasterPartnerController/Delete/5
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

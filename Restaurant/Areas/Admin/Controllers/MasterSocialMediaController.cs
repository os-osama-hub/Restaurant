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

    public class MasterSocialMediaController : Controller
    {
        public IRepository<MasterSocialMedia> MasterSocialMedia { get; }
        public IHostingEnvironment Host { get; }

        public MasterSocialMediaController(IRepository<MasterSocialMedia> _MasterSocialMedia, IHostingEnvironment _Host)
        {
            MasterSocialMedia = _MasterSocialMedia;
            Host = _Host;
        }
        // GET: MasterSocialMediaController
        public ActionResult Index(int id, int DeleteId)
        {
            if (DeleteId > 0)
            {
                MasterSocialMedia.Delete(DeleteId, null);
            }

            return View(MasterSocialMedia.ViewAdmin());
        }
        public ActionResult Active(int id)
        {
           MasterSocialMedia.Active(id);
            return RedirectToAction("Index");
        }


        // GET: MasterSocialMediaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MasterSocialMediaController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterSocialMediaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterSocialMediaModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                string ImageName = UploadImage(collection.File);
                var data = new MasterSocialMedia
                {
                    MasterSocialMediaId = collection.MasterSocialMediaId ,
                    MasterSocialMediaUrl = collection.MasterSocialMediaUrl ,
                    CreateId= collection.CreateId,
                    EditId= collection.EditId,
                    MasterSocialMediaImageUrl = ImageName
                };
                MasterSocialMedia.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterSocialMediaController/Edit/5
        public ActionResult Edit(int id)
        {
            MasterSocialMedia data = MasterSocialMedia.Find(id);
            var data2= new MasterSocialMediaModel
            {
                MasterSocialMediaId = data.MasterSocialMediaId,
                MasterSocialMediaUrl = data.MasterSocialMediaUrl,
                CreateId= data.CreateId,
                EditId= data.EditId,
                MasterSocialMediaImageUrl = data.MasterSocialMediaImageUrl
            };
            return View(data2);
        }

        // POST: MasterSocialMediaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterSocialMediaModel collection)
        {
            try
            {
                string ImageName = collection.File != null ? UploadImage(collection.File) : collection.MasterSocialMediaImageUrl;   
                var data = new MasterSocialMedia
                {
                    MasterSocialMediaId = collection.MasterSocialMediaId,
                    MasterSocialMediaUrl = collection.MasterSocialMediaUrl,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    MasterSocialMediaImageUrl = ImageName
                };
                if(string.IsNullOrEmpty(ImageName))
                {
                    var oldData = MasterSocialMedia.Find(id);
                    data.MasterSocialMediaImageUrl = oldData.MasterSocialMediaImageUrl;
                }
                MasterSocialMedia.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterSocialMediaController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MasterSocialMediaController/Delete/5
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

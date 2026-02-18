using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Areas.Admin.ViewModels;
using Restaurant.Models;
using Restaurant.Models.Repositores;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace Restaurant.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MasterSponserController : Controller
    {
        public IRepository<MasterSponser> MasterSponser { get; }
        public Microsoft.AspNetCore.Hosting.IHostingEnvironment Host { get; }

        public MasterSponserController(IRepository<MasterSponser> _MasterSponser,IHostingEnvironment _Host)
        {
            MasterSponser = _MasterSponser;
            Host = _Host;
        }
        // GET: MasterSponserController
        public ActionResult Index(int DeleteId)
        {
            if (DeleteId > 0)
            {
                MasterSponser.Delete(DeleteId, null);
            }
            return View(MasterSponser.ViewAdmin());
        }

        public ActionResult Active(int id)
        {
            MasterSponser.Active(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: MasterSponserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterSponserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterSponserModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                //when i but this code ..when i create new item ..it give me error ..so i coment it

                string ImageName = UploadImage(collection.File);
                var data = new MasterSponser
                {
                    MasterSponserId=collection.MasterSponserId,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    MasterSponserImageUrl =ImageName,
                };
                MasterSponser.Add(data);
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
            var data = MasterSponser.Find(id);
            var data2 = new MasterSponserModel
            {
                MasterSponserId=data.MasterSponserId,
                CreateId=data.CreateId,
                EditId=data.EditId,
                MasterSponserImageUrl=data.MasterSponserImageUrl,
            };
            return View(data2);
        }

        // POST: MasterSponserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterSponserModel collection)
        {
            try
            {
                string ImageName = collection.File != null ? UploadImage(collection.File) : collection.MasterSponserImageUrl;
                var data = new MasterSponser
                {
                    MasterSponserId=collection.MasterSponserId,
                    CreateId=collection.CreateId,
                    EditId=collection.EditId,
                    MasterSponserImageUrl=ImageName,
                };
                if (string.IsNullOrEmpty(ImageName))
                {
                    var oldData = MasterSponser.Find(id);
                    data.MasterSponserImageUrl = oldData.MasterSponserImageUrl;
                };
                MasterSponser.Update(id, data);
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

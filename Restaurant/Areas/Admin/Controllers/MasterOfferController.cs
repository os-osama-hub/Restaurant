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

    public class MasterOfferController : Controller
    {
        public IRepository<MasterOffer> MasterOffer { get; }
        public Microsoft.AspNetCore.Hosting.IHostingEnvironment Host { get; }

        public MasterOfferController(IRepository<MasterOffer> _MasterOffer, IHostingEnvironment _Host)
        {
            MasterOffer = _MasterOffer;
            Host = _Host;
        }
        // GET: MasterOfferController
        public ActionResult Index(int id, int DeleteId)
        {
            if (DeleteId > 0)
            {
                MasterOffer.Delete(DeleteId, null);
            }

            return View(MasterOffer.ViewAdmin());
        }
        public ActionResult Active(int id)
        {
            MasterOffer.Active(id);
            return RedirectToAction("Index");
        }
        // GET: MasterOfferController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MasterOfferController/Create
        public ActionResult Create()
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Required Dataaa...!");
                return View();
            }
            return View();
        }

        // POST: MasterOfferController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterOfferModel collection)
        {
            try
            {
                string ImageName = UploadImage(collection.File);
                var data = new MasterOffer()
                {
                    MasterOfferId = collection.MasterOfferId,
                    MasterOfferBreef = collection.MasterOfferBreef,
                    MasterOfferTitle = collection.MasterOfferTitle,
                    MasterOfferDesc = collection.MasterOfferDesc,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    MasterOfferImageUrl = ImageName
                };
                MasterOffer.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterOfferController/Edit/5
        public ActionResult Edit(int id)
        {
            MasterOffer data = MasterOffer.Find(id);
            var data2 = new MasterOfferModel()
            {
                MasterOfferId = data.MasterOfferId,
                MasterOfferBreef = data.MasterOfferBreef,
                MasterOfferTitle = data.MasterOfferTitle,
                MasterOfferDesc = data.MasterOfferDesc,
                CreateId = data.CreateId,
                EditId = data.EditId,
                MasterOfferImageUrl = data.MasterOfferImageUrl
            };
            return View(data2);
        }

        // POST: MasterOfferController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterOfferModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                string ImageName = collection.File != null ?UploadImage(collection.File) : collection.MasterOfferImageUrl;
                var data = new MasterOffer()
                {
                    MasterOfferId = collection.MasterOfferId,
                    MasterOfferBreef = collection.MasterOfferBreef,
                    MasterOfferTitle = collection.MasterOfferTitle,
                    MasterOfferDesc = collection.MasterOfferDesc,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    MasterOfferImageUrl = ImageName
                };
                if(string.IsNullOrEmpty(ImageName))
                {
                    var OldData = MasterOffer.Find(id);
                    data.MasterOfferImageUrl = OldData.MasterOfferImageUrl;
                }
                MasterOffer.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterOfferController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MasterOfferController/Delete/5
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

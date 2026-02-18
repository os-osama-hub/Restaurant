using Microsoft.EntityFrameworkCore;
using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class MasterCategoryMenuRepository : IRepository<MasterCategoryMenu>
    {
        public AppDbContext db { get; }
        public MasterCategoryMenuRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterCategoryMenu.Update(entity);
            db.SaveChanges();

        }

        public void Add(MasterCategoryMenu entity)
        {
            entity.IsDeleted = false;
            entity.IsActive = true;
            entity.CreateId = "";
            entity.CreateDate = DateTime.Now;
            db.MasterCategoryMenu.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterCategoryMenu entity)
        {
            entity = Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterCategoryMenu.Update(entity);
            db.SaveChanges();
        }

        public MasterCategoryMenu Find(int Id)
        {
            return db.MasterCategoryMenu.SingleOrDefault(m => m.MasterCategoryMenuId == Id);
        }

        public void Update(int Id, MasterCategoryMenu entity)
        {
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterCategoryMenu.Update(entity);
            db.SaveChanges();
        }

        public List<MasterCategoryMenu> ViewAdmin()
        {
            return db.MasterCategoryMenu.Where(m => m.IsDeleted == false).ToList();
        }

        public List<MasterCategoryMenu> ViewClient()
        {
            return db.MasterCategoryMenu.Where(m => m.IsDeleted == false && m.IsActive == true).ToList();
        }
    }
}

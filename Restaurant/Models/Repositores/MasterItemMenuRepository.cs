using Microsoft.EntityFrameworkCore;
using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class MasterItemMenuRepository : IRepository<MasterItemMenu>
    {
        public AppDbContext db { get; }
        public MasterItemMenuRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            db.MasterItemMenu.Update(entity);
            db.SaveChanges();

        }

        public void Add(MasterItemMenu entity)
        {
            entity.CreateId = " ";
            entity.CreateDate = DateTime.Now;
            entity.IsActive = true;
            entity.IsDeleted = false;
            db.MasterItemMenu.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterItemMenu entity)
        {
            entity = Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterItemMenu.Update(entity);
            db.SaveChanges();
        }

        public MasterItemMenu Find(int Id)
        {
            return db.MasterItemMenu.SingleOrDefault(m => m.MasterItemMenuId == Id);
        }

        public void Update(int Id, MasterItemMenu entity)
        {
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterItemMenu.Update(entity);
            db.SaveChanges();
        }

        public List<MasterItemMenu> ViewAdmin()
        {
            return db.MasterItemMenu.Where(m => m.IsDeleted == false).Include(x=>x.MasterCategoryMenu).Include(a=>a.MasterCategoryMenu).ToList();
        }

        public List<MasterItemMenu> ViewClient()
        {
            return db.MasterItemMenu.Where(m => m.IsDeleted == false && m.IsActive == true).Include(a=>a.MasterCategoryMenu).ToList();
        }
    }
}

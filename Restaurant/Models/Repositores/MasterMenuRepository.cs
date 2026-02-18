
using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class MasterMenuRepository : IRepository<MasterMenu>
    {
        public AppDbContext db { get; }
        public MasterMenuRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            db.MasterMenu.Update(entity);
            db.SaveChanges();
 
        }

        public void Add(MasterMenu entity)
        {
            entity.IsDeleted = false;
            entity.IsActive = true;
            entity.CreateId="";
            entity.CreateDate=DateTime.Now;
            db.MasterMenu.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterMenu entity)
        {
            entity =Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId="";
            entity.EditDate=DateTime.Now;
            db.MasterMenu.Update(entity);
            db.SaveChanges();
        }

        public MasterMenu Find(int Id)
        {
            return db.MasterMenu.SingleOrDefault(m => m.MasterMenuId == Id);
        }

        public void Update(int Id, MasterMenu entity)
        {
            entity.EditId="";
            entity.EditDate=DateTime.Now;
            db.MasterMenu.Update(entity);
            db.SaveChanges();
        }

        public List<MasterMenu> ViewAdmin()
        {
            return db.MasterMenu.Where(m => m.IsDeleted == false).ToList();
        }

        public List<MasterMenu> ViewClient()
        {
            return db.MasterMenu.Where(m => m.IsDeleted == false && m.IsActive == true ).ToList();
        }
    }
}

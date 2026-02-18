using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class MasterServicesRepository : IRepository<MasterServices>
    {
        public AppDbContext db { get; }
        public MasterServicesRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            db.MasterServices.Update(entity);
            db.SaveChanges();

        }

        public void Add(MasterServices entity)
        {
            entity.CreateId = "";
            entity.CreateDate = DateTime.Now;
            entity.IsActive = true;
            entity.IsDeleted = false;
            db.MasterServices.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterServices entity)
        {
            entity = Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterServices.Update(entity);
            db.SaveChanges();
        }

        public MasterServices Find(int Id)
        {
            return db.MasterServices.SingleOrDefault(m => m.MasterServicesId == Id);
        }

        public void Update(int Id, MasterServices entity)
        {
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterServices.Update(entity);
            db.SaveChanges();
        }

        public List<MasterServices> ViewAdmin()
        {
            return db.MasterServices.Where(m => m.IsDeleted == false).ToList();
        }

        public List<MasterServices> ViewClient()
        {
            return db.MasterServices.Where(m => m.IsDeleted == false && m.IsActive == true).ToList();
        }
    }
}

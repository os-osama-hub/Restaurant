using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class MasterWorkingHoursRepository : IRepository<MasterWorkingHours>
    {
        public AppDbContext db { get; }
        public MasterWorkingHoursRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            db.MasterWorkingHours.Update(entity);
            db.SaveChanges();

        }

        public void Add(MasterWorkingHours entity)
        {
            entity.CreateId = "";
            entity.CreateDate = DateTime.Now;
            entity.IsActive = true;
            entity.IsDeleted = false;
            db.MasterWorkingHours.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterWorkingHours entity)
        {
            entity = Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterWorkingHours.Update(entity);
            db.SaveChanges();
        }

        public MasterWorkingHours Find(int Id)
        {
            return db.MasterWorkingHours.SingleOrDefault(m => m.MasterWorkingHoursId == Id);
        }

        public void Update(int Id, MasterWorkingHours entity)
        {
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterWorkingHours.Update(entity);
            db.SaveChanges();
        }

        public List<MasterWorkingHours> ViewAdmin()
        {
            return db.MasterWorkingHours.Where(m => m.IsDeleted == false).ToList();
        }

        public List<MasterWorkingHours> ViewClient()
        {
            return db.MasterWorkingHours.Where(m => m.IsDeleted == false && m.IsActive == true).ToList();
        }
    }
}

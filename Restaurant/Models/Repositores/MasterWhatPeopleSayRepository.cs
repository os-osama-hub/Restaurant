
using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class MasterWhatPeopleSayRepository : IRepository<MasterWhatPeopleSay>
    {
        public AppDbContext db { get; }
        public MasterWhatPeopleSayRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            db.MasterWhatPeopleSay.Update(entity);
            db.SaveChanges();

        }

        public void Add(MasterWhatPeopleSay entity)
        {
            entity.CreateId = " ";
            entity.CreateDate = DateTime.Now;
            entity.IsActive = true;
            entity.IsDeleted = false;
            db.MasterWhatPeopleSay.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterWhatPeopleSay entity)
        {
            entity = Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterWhatPeopleSay.Update(entity);
            db.SaveChanges();
        }

        public MasterWhatPeopleSay Find(int Id)
        {
            return db.MasterWhatPeopleSay.SingleOrDefault(m => m.MasterWhatPeopleSayId == Id);
        }

        public void Update(int Id, MasterWhatPeopleSay entity)
        {
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterWhatPeopleSay.Update(entity);
            db.SaveChanges();
        }

        public List<MasterWhatPeopleSay> ViewAdmin()
        {
            return db.MasterWhatPeopleSay.Where(m => m.IsDeleted == false).ToList();
        }

        public List<MasterWhatPeopleSay> ViewClient()
        {
            return db.MasterWhatPeopleSay.Where(m => m.IsDeleted == false && m.IsActive == true).ToList();
        }
    }
}

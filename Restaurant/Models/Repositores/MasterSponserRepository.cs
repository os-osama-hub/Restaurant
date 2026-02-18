
using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class MasterSponserRepository : IRepository<MasterSponser>
    {
        public AppDbContext db { get; }
        public MasterSponserRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            db.MasterSponser.Update(entity);
            db.SaveChanges();

        }

        public void Add(MasterSponser entity)
        {
            entity.CreateId = " ";
            entity.CreateDate = DateTime.Now;
            entity.IsActive = true;
            entity.IsDeleted = false;
            db.MasterSponser.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterSponser entity)
        {
            entity = Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterSponser.Update(entity);
            db.SaveChanges();
        }

        public MasterSponser Find(int Id)
        {
            return db.MasterSponser.SingleOrDefault(x => x.MasterSponserId == Id);
        }

        public void Update(int Id, MasterSponser entity)
        {
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterSponser.Update(entity);
            db.SaveChanges();
        }

        public List<MasterSponser> ViewAdmin()
        {
            return db.MasterSponser.Where(m => m.IsDeleted == false).ToList();
        }

        public List<MasterSponser> ViewClient()
        {
            return db.MasterSponser.Where(m => m.IsDeleted == false && m.IsActive == true).ToList();
        }
    }
}

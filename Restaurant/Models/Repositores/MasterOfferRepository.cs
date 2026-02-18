using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class MasterOfferRepository : IRepository<MasterOffer>
    {
        public AppDbContext db { get; }
        public MasterOfferRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterOffer.Update(entity);
            db.SaveChanges();

        }

        public void Add(MasterOffer entity)
        {
            entity.CreateId = "";
            entity.CreateDate = DateTime.Now;
            entity.IsActive = true;
            entity.IsDeleted = false;
            db.MasterOffer.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterOffer entity)
        {
            entity = Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterOffer.Update(entity);
            db.SaveChanges();
        }

        public MasterOffer Find(int Id)
        {
            return db.MasterOffer.SingleOrDefault(m => m.MasterOfferId == Id);
        }

        public void Update(int Id, MasterOffer entity)
        {
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterOffer.Update(entity);
            db.SaveChanges();
        }

        public List<MasterOffer> ViewAdmin()
        {
            return db.MasterOffer.Where(m => m.IsDeleted == false).ToList();
        }

        public List<MasterOffer> ViewClient()
        {
            return db.MasterOffer.Where(m => m.IsDeleted == false && m.IsActive == true).ToList();
        }
    }
}

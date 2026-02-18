using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class MasterPartnerRepository : IRepository<MasterPartner>
    {
        public AppDbContext db { get; }
        public MasterPartnerRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            db.MasterPartner.Update(entity);
            db.SaveChanges();

        }

        public void Add(MasterPartner entity)
        {
            entity.CreateId = "";
            entity.CreateDate = DateTime.Now;
            entity.IsActive = true;
            entity.IsDeleted = false;
            db.MasterPartner.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterPartner entity)
        {
            entity = Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterPartner.Update(entity);
            db.SaveChanges();
        }

        public MasterPartner Find(int Id)
        {
            return db.MasterPartner.SingleOrDefault(m => m.MasterPartnerId == Id);
        }

        public void Update(int Id, MasterPartner entity)
        {
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterPartner.Update(entity);
            db.SaveChanges();
        }

        public List<MasterPartner> ViewAdmin()
        {
            return db.MasterPartner.Where(m => m.IsDeleted == false).ToList();
        }

        public List<MasterPartner> ViewClient()
        {
            return db.MasterPartner.Where(m => m.IsDeleted == false && m.IsActive == true).ToList();
        }
    }
}

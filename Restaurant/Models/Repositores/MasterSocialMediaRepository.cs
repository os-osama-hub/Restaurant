using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class MasterSocialMediaRepository : IRepository<MasterSocialMedia>
    {
        public AppDbContext db { get; }
        public MasterSocialMediaRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            db.MasterSocialMedia.Update(entity);
            db.SaveChanges();

        }

        public void Add(MasterSocialMedia entity)
        {
            entity.CreateId = "";
            entity.CreateDate = DateTime.Now;
            entity.IsActive = true;
            entity.IsDeleted = false;
            db.MasterSocialMedia.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterSocialMedia entity)
        {
            entity = Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterSocialMedia.Update(entity);
            db.SaveChanges();
        }

        public MasterSocialMedia Find(int Id)
        {
            return db.MasterSocialMedia.SingleOrDefault(m => m.MasterSocialMediaId == Id);
        }

        public void Update(int Id, MasterSocialMedia entity)
        {
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterSocialMedia.Update(entity);
            db.SaveChanges();
        }

        public List<MasterSocialMedia> ViewAdmin()
        {
            return db.MasterSocialMedia.Where(m => m.IsDeleted == false).ToList();
        }

        public List<MasterSocialMedia> ViewClient()
        {
            return db.MasterSocialMedia.Where(m => m.IsDeleted == false && m.IsActive == true).ToList();
        }
    }
}

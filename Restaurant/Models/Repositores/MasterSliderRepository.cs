using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class MasterSliderRepository : IRepository<MasterSlider>
    {
        public AppDbContext db { get; }
        public MasterSliderRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            db.MasterSlider.Update(entity);
            db.SaveChanges();

        }

        public void Add(MasterSlider entity)
        {
            entity.CreateId = "";
            entity.CreateDate = DateTime.Now;
            entity.IsActive = true;
            entity.IsDeleted = false;
            db.MasterSlider.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, MasterSlider entity)
        {
            entity = Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterSlider.Update(entity);
            db.SaveChanges();
        }

        public MasterSlider Find(int Id)
        {
            return db.MasterSlider.SingleOrDefault(m => m.MasterSliderId == Id);
        }

        public void Update(int Id, MasterSlider entity)
        {
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.MasterSlider.Update(entity);
            db.SaveChanges();
        }

        public List<MasterSlider> ViewAdmin()
        {
            return db.MasterSlider.Where(m => m.IsDeleted == false).ToList();
        }

        public List<MasterSlider> ViewClient()
        {
            return db.MasterSlider.Where(m => m.IsDeleted == false && m.IsActive == true).ToList();
        }
    }
}

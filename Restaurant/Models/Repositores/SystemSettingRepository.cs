using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class SystemSettingRepository : IRepository<SystemSetting>
    {
        public AppDbContext db { get; }
        public  SystemSettingRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            entity.IsActive = !entity.IsActive;
            db.SystemSetting.Update(entity);
            db.SaveChanges();

        }

        public void Add(SystemSetting entity)
        {
            entity.CreateId = "";
            entity.CreateDate = DateTime.Now;
            entity.IsActive = true;
            entity.IsDeleted = false;
            db.SystemSetting.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, SystemSetting entity)
        {
            entity = Find(Id);
            entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.SystemSetting.Update(entity);
            db.SaveChanges();
        }

        public SystemSetting Find(int Id)
        {
            return db.SystemSetting.SingleOrDefault(m => m.SystemSettingId == Id);
        }

        public void Update(int Id, SystemSetting entity)
        {
            entity.EditId = "";
            entity.EditDate = DateTime.Now;
            db.SystemSetting.Update(entity);
            db.SaveChanges();
        }

        public List<SystemSetting> ViewAdmin()
        {
            return db.SystemSetting.Where(m => m.IsDeleted == false).ToList();
        }

        public List<SystemSetting> ViewClient()
        {
            return db.SystemSetting.Where(m => m.IsDeleted == false && m.IsActive == true).ToList();
        }
    }
}

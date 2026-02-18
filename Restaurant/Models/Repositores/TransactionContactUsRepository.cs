using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class TransactionContactUsRepository : IRepository<TransactionContactUs>
    {
        public AppDbContext db { get; }
        public TransactionContactUsRepository(AppDbContext _db)
        {
            db = _db;
        }


        public void Active(int Id)
        {
            var entity = Find(Id);
            //entity.IsActive = !entity.IsActive;
            //db.SystemSetting.Update(entity);
            db.SaveChanges();

        }

        public void Add(TransactionContactUs entity)
        {
            entity.CreateId = "";
            entity.CreateDate = DateTime.Now;
            //entity.IsActive = true;
            //entity.IsDeleted = false;
            db.TransactionContactUs.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, TransactionContactUs entity)
        {
            entity = Find(Id);
            //entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            //entity.EditId = "";
            //entity.EditDate = DateTime.Now;
            db.TransactionContactUs.Update(entity);
            db.SaveChanges();
        }

        public TransactionContactUs Find(int Id)
        {
            return db.TransactionContactUs.SingleOrDefault(m => m.TransactionContactUsId == Id);
        }

        public void Update(int Id, TransactionContactUs entity)
        {
            //entity.EditId = "";
            //entity.EditDate = DateTime.Now;
            db.TransactionContactUs.Update(entity);
            db.SaveChanges();
        }



        public List<TransactionContactUs> ViewAdmin()
        {
            return db.TransactionContactUs.ToList();
        }

        public List<TransactionContactUs> ViewClient()
        {
            return db.TransactionContactUs.ToList();
        }
    }
}

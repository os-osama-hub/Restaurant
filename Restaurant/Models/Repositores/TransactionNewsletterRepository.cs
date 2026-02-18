using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class TransactionNewsletterRepository : IRepository<TransactionNewsletter>
    {
        public AppDbContext db { get; }
        public TransactionNewsletterRepository(AppDbContext _db)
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

        public void Add(TransactionNewsletter entity)
        {
            entity.CreateId = "";
            entity.CreateDate = DateTime.Now;
            //entity.IsActive = true;
            //entity.IsDeleted = false;
            db.TransactionNewsletter.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, TransactionNewsletter entity)
        {
            entity = Find(Id);
            //entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            //entity.EditId = "";
            //entity.EditDate = DateTime.Now;
            db.TransactionNewsletter.Update(entity);
            db.SaveChanges();
        }

        public TransactionNewsletter Find(int Id)
        {
            return db.TransactionNewsletter.SingleOrDefault(m => m.TransactionNewsletterId == Id);
        }

        public void Update(int Id, TransactionNewsletter entity)
        {
            //entity.EditId = "";
            //entity.EditDate = DateTime.Now;
            db.TransactionNewsletter.Update(entity);
            db.SaveChanges();
        }



        public List<TransactionNewsletter> ViewAdmin()
        {
            return db.TransactionNewsletter.ToList();
        }

        public List<TransactionNewsletter> ViewClient()
        {
            return db.TransactionNewsletter.ToList();
        }
    }
}

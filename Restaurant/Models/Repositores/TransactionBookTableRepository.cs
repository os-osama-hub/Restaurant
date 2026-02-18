using Restaurant.Data;

namespace Restaurant.Models.Repositores
{
    public class TransactionBookTableRepository : IRepository<TransactionBookTable>
    {
        public AppDbContext db { get; }
        public TransactionBookTableRepository(AppDbContext _db)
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

        public void Add(TransactionBookTable entity)
        {
            entity.CreateId = "";
            entity.CreateDate = DateTime.Now;
            //entity.IsActive = true;
            //entity.IsDeleted = false;
            db.TransactionBookTable.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int Id, TransactionBookTable entity)
        {
            entity = Find(Id);
            //entity.IsDeleted = true;//هون زي كانو بس اخفيناه بدون ما نحذفه من الداتا بيس
            //entity.EditId = "";
            //entity.EditDate = DateTime.Now;
            db.TransactionBookTable.Update(entity);
            db.SaveChanges();
        }

        public TransactionBookTable Find(int Id)
        {
            return db.TransactionBookTable.SingleOrDefault(m => m.TransactionBookTableId == Id);
        }

        public void Update(int Id, TransactionBookTable entity)
        {
            //entity.EditId = "";
            //entity.EditDate = DateTime.Now;
            db.TransactionBookTable.Update(entity);
            db.SaveChanges();
        }

        //public List<TransactionBookTable> ViewAdmin()
        //{
        //    throw new NotImplementedException();
        //}

        //public List<TransactionBookTable> ViewClient()
        //{
        //    throw new NotImplementedException();
        //}

        public List<TransactionBookTable> ViewAdmin()
        {
            return db.TransactionBookTable.ToList();
        }

        public List<TransactionBookTable> ViewClient()
        {
            return db.TransactionBookTable.ToList();
        }
    }
}

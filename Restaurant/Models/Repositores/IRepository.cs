namespace Restaurant.Models.Repositores
{
    public interface IRepository<T>
    {
        void Add(T entity);
        void Delete(int Id, T entity);
        void Active(int Id);
        void Update(int Id, T entity);
        List<T> ViewAdmin();
        List<T> ViewClient();

        T Find(int Id);
    }
}

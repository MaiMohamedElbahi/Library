
using Library.Data;

namespace Library.Repo
{
    public class GenRepo<T> : IGenRepo<T> where T : class
    {
        private readonly AppDbContext _dp;
        public GenRepo(AppDbContext dp)
        {
            _dp = dp;
        }
       public void Add(T item)
        {
            _dp.Add(item);
            _dp.SaveChanges();
        }

       public void Delete(int id)
        {
           var entity = _dp.Set<T>().Find(id);
            _dp.Set<T>().Remove(entity);
            _dp.SaveChanges();
        }

        public void Update(T item)
        {
            _dp.Update(item);
            _dp.SaveChanges();
        }
        public T GetById(int id)
        {
            var entity = _dp.Set<T>().Find(id);
            return entity;
        }
        public List<T> GetAll()
        {
            return _dp.Set<T>().ToList();
        }
    }
}

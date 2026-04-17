//using Microsoft.EntityFrameworkCore;
//using TaskManagerApplications.Data;
//using TaskManagerApplications.Repository.IRepository;

//namespace TaskManagerApplications.Repository.Repository
//{
//    public class Repository<T> : IRepository<T> where T : class
//    {
//        private readonly ApplicationDbContext _context;
//        public DbSet<T> dbSet;

//        public Repository(ApplicationDbContext context)
//        {
//            context = _context;
//            this.dbSet = _context.Set<T>();
//        }

//        public void Add(T entity)
//        {
//            dbSet.Add(entity);

//        }

//        public void Update(T entity)
//        {
//            dbSet.Update(entity);
//        }

//        public void Remove(T entity)
//        {
//            dbSet.Remove(entity);
//        }

//        public IEnumerable<T> GetAll()
//        {
//            throw new NotImplementedException();
//        }
//    }
//}
 
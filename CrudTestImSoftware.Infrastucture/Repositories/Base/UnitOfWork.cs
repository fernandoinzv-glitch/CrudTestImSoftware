using CrudTestImSoftware.Core.Application.Interfaces;
using CrudTestImSoftware.Infrastucture.Persistance;


namespace CrudTestImSoftware.Infrastucture.Repositories.Base
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationContext _context;
        private readonly Dictionary<Type, object> _repositories;
        public UnitOfWork(ApplicationContext context)
        {
            _context = context;
            _repositories = [];
        }
        public void Dispose()
        {
            _context.Dispose();
        }

        public IRepository<T> GetRepository<T>() where T : class
        {
            if (_repositories.TryGetValue(typeof(T), out var repository))
            {
                return (IRepository<T>)repository;
            }

            var newRepository = new BaseRepository<T>(_context);
            _repositories.Add(typeof(T), newRepository);
            return newRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
           return await _context.SaveChangesAsync();
        }
    }
}

using Login.SZ.Server.Data.Contexts;
using Login.SZ.Server.Entities;
using Login.SZ.Server.Repositories;
using Login.SZ.Server.Repositories.Contract;
using System.Collections;

namespace Login.SZ.Server.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreIdentityDbContext _context;
        private Hashtable _repositories;
        public UnitOfWork(StoreIdentityDbContext context)
        {
            _context = context;
            _repositories = new Hashtable();
        }
        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public IGenericRepository<TEntity, TKey> Repositories<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var type = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repository = new GenericRepository<TEntity, TKey>(_context);

                _repositories.Add(type, repository);

            }
            return _repositories[type] as IGenericRepository<TEntity, TKey>;

        }
    }
}

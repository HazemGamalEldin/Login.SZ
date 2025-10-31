using Login.SZ.Server.Entities;

namespace Login.SZ.Server.Repositories.Contract
{
    public interface IUnitOfWork
    {
        Task<int> CompleteAsync();

        IGenericRepository<TEntity, TKey> Repositories<TEntity, TKey>() where TEntity : BaseEntity<TKey>;
    }
}

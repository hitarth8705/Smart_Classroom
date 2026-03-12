using SmartClassroom.Core.Entities;
using SmartClassroom.Core.Interfaces;
using SmartClassroom.Infrastructure.Data;
using System.Collections;

namespace SmartClassroom.Infrastructure.Repositories
{
    public class JsonUnitOfWork : IUnitOfWork
    {
        private readonly JsonDb _db;
        private Hashtable _repositories;

        public JsonUnitOfWork(JsonDb db)
        {
            _db = db;
        }

        public async Task<int> Complete()
        {
            _db.Save();
            return 1;
        }

        public void Dispose()
        {
            // No cleanup needed for JsonDb
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            if (_repositories == null) _repositories = new Hashtable();

            var type = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryInstance = new JsonRepository<TEntity>(_db);
                _repositories.Add(type, repositoryInstance);
            }

            return (IGenericRepository<TEntity>)_repositories[type];
        }
    }
}

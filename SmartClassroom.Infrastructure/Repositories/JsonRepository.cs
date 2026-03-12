using SmartClassroom.Core.Entities;
using SmartClassroom.Core.Interfaces;
using SmartClassroom.Infrastructure.Data;

namespace SmartClassroom.Infrastructure.Repositories
{
    public class JsonRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly JsonDb _db;

        public JsonRepository(JsonDb db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return _db.GetCollection<T>();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return _db.GetCollection<T>().FirstOrDefault(x => x.Id == id);
        }

        public void Add(T entity)
        {
            var collection = _db.GetCollection<T>();
            if (entity.Id == 0)
            {
                entity.Id = collection.Count > 0 ? collection.Max(x => x.Id) + 1 : 1;
            }
            collection.Add(entity);
            _db.UpdateCollection(collection);
        }

        public void Update(T entity)
        {
            var collection = _db.GetCollection<T>();
            var index = collection.FindIndex(x => x.Id == entity.Id);
            if (index != -1)
            {
                collection[index] = entity;
                _db.UpdateCollection(collection);
            }
        }

        public void Delete(T entity)
        {
            var collection = _db.GetCollection<T>();
            var item = collection.FirstOrDefault(x => x.Id == entity.Id);
            if (item != null)
            {
                collection.Remove(item);
                _db.UpdateCollection(collection);
            }
        }
    }
}

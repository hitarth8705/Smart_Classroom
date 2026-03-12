using System;
using System.Threading.Tasks;
using SmartClassroom.Core.Entities;

namespace SmartClassroom.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<T> Repository<T>() where T : BaseEntity;
        Task<int> Complete();
    }
}


using CrudTestImSoftware.Core.Application.Dto;

namespace CrudTestImSoftware.Core.Application.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetById(int id);

        Task<T> Add(T entity);
        void Update(T entity);

        Task Delete(int id);
        Task<Response<PaginatedListInfo<T>>> GetPagedData(Pagination pagination);
    }
}

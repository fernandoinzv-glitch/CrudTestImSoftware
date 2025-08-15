using CrudTestImSoftware.Core.Application.Dto;
using CrudTestImSoftware.Core.Application.Interfaces;
using CrudTestImSoftware.Infrastucture.Persistance;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace CrudTestImSoftware.Infrastucture.Repositories.Base
{
    public class BaseRepository<T> : IRepository<T> where T : class
    {
        /// <summary>
        /// The entities
        /// </summary>
        protected readonly DbSet<T> _entities;
        public BaseRepository(ApplicationContext context)
        {
            _entities = context.Set<T>();
        }
        /// <summary>
        /// Adds the specified entity.
        /// </summary>
        /// <param name="entity">The entity.</param>
        public async Task<T> Add(T entity)
        {
           var result = await _entities.AddAsync(entity);
            return result.Entity;

        }
        /// <summary>
        /// Adds the range.
        /// </summary>
        /// <param name="entities">The entities.</param>
        public async Task AddRange(IEnumerable<T> entities)
        {
            await _entities.AddRangeAsync(entities);
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public async Task Delete(int id)
        {
            var entity = await GetById(id);
            if (entity != null)
                _entities.Remove(entity);
        }

        /// <summary>
        /// Gets all.
        /// </summary>
        /// <returns>IEnumerable&lt;T&gt;.</returns>
        public IEnumerable<T> GetAll()
        {
            return _entities.AsEnumerable();
        }

        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>System.Nullable&lt;T&gt;.</returns>
        public async Task<T?> GetById(int id)
        {
            return await _entities.FindAsync(id);
        }
        /// <summary>
        /// Gets the paged list.
        /// </summary>
        /// <param name="page">The page.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <returns>Response&lt;IEnumerable&lt;T&gt;&gt;.</returns>
        public async  Task<Core.Application.Dto.Response<PaginatedListInfo<T>>> GetPagedData(Pagination page)
        {
            var pagedList = Create(_entities.AsNoTracking().Skip(((page.PageNumber - 1) * page.PageRecords)).Take(page.PageRecords), _entities.Count(),
                page.PageNumber, page.PageRecords, page.SortColumn, page.SortOrder);
            var paginationListInfo = new PaginatedListInfo<T>()
            {
                PageCount = pagedList.TotalPages,
                PageSize = pagedList.PageSize,
                PageNumber = page.PageNumber,
                TotalCount = _entities.Count(),
                Values = pagedList
            };
            var response = new Core.Application.Dto.Response<PaginatedListInfo<T>>();
            response.SetSuccess();
            response.ResultEntity = paginationListInfo;
            return response;
        }

        /// <summary>
        /// Removes the batch.
        /// </summary>
        /// <param name="entitiesToDelete">The entities to delete.</param>
        public void RemoveBatch(List<T> entitiesToDelete)
        {
            _entities.RemoveRange(entitiesToDelete);
        }

        /// <summary>
        /// Updates the specified entity.
        /// </summary>
        /// <param name="entity">The entity.</param>
        public void Update(T entity)
        {
            _entities.Update(entity);
        }
        private static PagedList<T> Create(IEnumerable<T> source, int totalItems, int pageNumber, int pageSize, string? sortColumn = null, string? sortOrder = null)
        {
            if (sortColumn == null) return new PagedList<T>(source.ToList(), totalItems, pageNumber, pageSize);
            return new PagedList<T>(source.AsQueryable().OrderBy(sortColumn + " " + sortOrder).ToList(), totalItems, pageNumber, pageSize);
        }

    }
}

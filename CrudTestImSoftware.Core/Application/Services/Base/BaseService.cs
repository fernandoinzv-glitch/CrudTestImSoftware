using CrudTestImSoftware.Core.Application.Dto;
using CrudTestImSoftware.Core.Application.Interfaces;
using CrudTestImSoftware.Core.Domain.Entities;


namespace CrudTestImSoftware.Core.Application.Services.Base
{
    public abstract class BaseService<T,TDto> where T : class
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICustomMapper<TDto,T> _mapper;
        private readonly IRepository<T> _repository;
        public BaseService(IUnitOfWork unitOfWork, ICustomMapper<TDto, T> mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _repository = _unitOfWork.GetRepository<T>();
            _mapper = mapper;
        }
        public virtual async Task<Response<T>> Add(T entity) 
        {
            var result =  await _repository.Add(entity);
            await _unitOfWork.SaveChangesAsync();
            var response = new Response<T>();
            response.SetSuccess();
            response.ResultEntity = result;
            return response;
        }
        public virtual async Task<Response> Update(TDto dto, int id)
        {
            var mappedEntity = _mapper.Map(dto);
            typeof(T).GetProperty("Id")?.SetValue(mappedEntity,id);
            _repository.Update(mappedEntity);
            await _unitOfWork.SaveChangesAsync();
            var response = new Response();
            response.SetSuccess();
            return response;
        }
        public virtual async Task<Response> Delete(int id)
        {
            await _repository.Delete(id);
            await _unitOfWork.SaveChangesAsync();
            var response = new Response();
            response.SetSuccess();
            return response;
        }
        public virtual async Task<Response<PaginatedListInfo<T>>> GetPagedData(Pagination pagination)
        {
            var entities = await _repository.GetPagedData(pagination);
            return entities;
        }
    }
}

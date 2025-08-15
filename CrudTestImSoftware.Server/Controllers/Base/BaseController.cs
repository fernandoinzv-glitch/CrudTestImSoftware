using CrudTestImSoftware.Core.Application.Dto;
using CrudTestImSoftware.Core.Application.Services.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudTestImSoftware.Api.Controllers.Base
{
    /// <summary>
    /// Base controller with all of the basic operations
    /// </summary>
    /// <typeparam name="TEntity">The type of the t entity.</typeparam>
    /// <typeparam name="TCreateDTO">The type of the t create dto.</typeparam>
    /// <typeparam name="TUpdateDTO">The type of the t update dto.</typeparam>
    /// <param name="crudService"></param>
    /// <remarks>Injects an implementation of crudService</remarks>
    [ApiController]
    [Route("[controller]/{action=Index}")]
    public abstract class BaseController<TEntity, TDto> : ControllerBase
        where TEntity : class
        where TDto : class
    {
        protected readonly BaseService<TEntity,TDto> crudService;
        public BaseController(BaseService<TEntity,TDto> service) 
        {
            crudService = service;
        }

        [HttpPost, Route("create")]
        public virtual async Task<IActionResult> Insert([FromBody] TEntity dto)
        {

            return Ok(await crudService.Add(dto));
        }
        [HttpPut, Route("{id}")]
        public virtual async Task<IActionResult> Update([FromBody] TDto dto, [FromRoute] int id)
        {

            return Ok(await crudService.Update(dto, id));
        }

        [HttpDelete, Route("{id}")]
        public virtual async Task<IActionResult> Delete(int id)
        {
            return Ok(await crudService.Delete(id));
        }
        [HttpGet("page")]

        public async Task<IActionResult> GetPagedData([FromQuery] Pagination paging)
        {
            return Ok(await crudService.GetPagedData(paging));
        }

    }
}

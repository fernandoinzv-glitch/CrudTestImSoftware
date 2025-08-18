using Azure;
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
    /// <typeparam name="TDto">The type of the t dto.</typeparam>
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

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }


            var response = await crudService.Add(dto);
            if(response.IsValid)
                   return Ok(response);
            return BadRequest(response);
        }
        [HttpPut, Route("{id}")]
        public virtual async Task<IActionResult> Update([FromBody] TDto dto, [FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }


            var response = await crudService.Update(dto, id);
            if (response.IsValid)
                return Ok(response);
            return BadRequest(response);
        }

        [HttpDelete, Route("{id}")]
        public virtual async Task<IActionResult> Delete(int id)
        {
           var response =await crudService.Delete(id);
            if (response.IsValid)
                return Ok(response);
            return BadRequest(response);
        }
        [HttpGet("page")]

        public async Task<IActionResult> GetPagedData([FromQuery] Pagination paging)
        {
            return Ok(await crudService.GetPagedData(paging));
        }

    }
}

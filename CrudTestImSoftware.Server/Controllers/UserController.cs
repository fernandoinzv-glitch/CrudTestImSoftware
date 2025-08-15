using CrudTestImSoftware.Api.Controllers.Base;
using CrudTestImSoftware.Core.Application.Dto;
using CrudTestImSoftware.Core.Application.Services;
using CrudTestImSoftware.Core.Application.Services.Base;
using CrudTestImSoftware.Core.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudTestImSoftware.Api.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UserController : BaseController<User, UserDto>
    {
        public UserController(UserService service) : base(service)
        {
        }
    }
}

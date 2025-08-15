using CrudTestImSoftware.Core.Application.Dto;
using CrudTestImSoftware.Core.Application.Interfaces;
using CrudTestImSoftware.Core.Application.Services.Base;
using CrudTestImSoftware.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudTestImSoftware.Core.Application.Services
{
    public class UserService:BaseService<User,UserDto>
    {
        public UserService(IUnitOfWork unitOfWork,ICustomMapper<UserDto,User> mapper) : base(unitOfWork,mapper)
        {

        }
    }
}

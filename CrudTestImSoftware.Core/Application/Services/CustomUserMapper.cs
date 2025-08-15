using CrudTestImSoftware.Core.Application.Dto;
using CrudTestImSoftware.Core.Application.Interfaces;
using CrudTestImSoftware.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudTestImSoftware.Core.Application.Services
{
    public class CustomUserMapper : ICustomMapper<UserDto, User>
    {
        public User Map(UserDto source)
        {
            return new User
            {
                Age = source.Age,
                Email = source.Email,
                Name = source.Name,
            };
        }
    }
}

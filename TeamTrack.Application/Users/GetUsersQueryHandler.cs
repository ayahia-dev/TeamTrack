using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamTrack.Domain.Identity;
using TeamTrack.Domain.Users;

namespace TeamTrack.Application.Users
{
    public class GetUsersQueryHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUsersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UsersListResponseDto> HandleAsync(GetUsersQuery query)
        {
            var users = await _unitOfWork.Users.GetUsersAsync(
                query.Name,
                query.CreatedFrom,
                query.CreatedTo,
                query.Page,
                query.PageSize
            );

            var totalCount = await _unitOfWork.Users.CountAsync(
                query.Name,
                query.CreatedFrom,
                query.CreatedTo
            );

            return new UsersListResponseDto
            {
                Users = users.Select(u => new UserDto
                {
                    Name = u.UserName,
                    Email = u.Email.Value,
                    Role = u.Role.ToString(),
                    CreatedAt = u.CreatedDate
                }).ToList(),
                TotalCount = totalCount
            };
        }
    }
}


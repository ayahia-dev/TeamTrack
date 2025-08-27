using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TeamTrack.Domain.Users;
using TeamTrack.Domain.Identity;

namespace TeamTrack.Application.Users;

public class RegisterUserCommandHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(RegisterUserCommand command)
    {
        var existingUser = await _unitOfWork.Users.GetByEmailAsync(command.Email);
        if (existingUser != null)
        {
            throw new Exception("Email is already registered.");
        }

        var email = new Email(command.Email);
        var password = new Password(command.Password);

        if (!Enum.TryParse<UserRole>(command.Role, out var role))
        {
            throw new Exception("Invalid role.");
        }

        var user = new User(command.UserName, email, password, role);

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync(); 
    }
}
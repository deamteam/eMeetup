using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Application.Abstractions.Data;
using eMeetup.Modules.Users.Domain.Interfaces.Repositories;
using eMeetup.Modules.Users.Domain.Users;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Users.Application.Users.SetPersonalInfo;

internal sealed class SetPersonalInfoCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,   
    IUnitOfWork unitOfWork)
    : ICommandHandler<SetPersonalInfoCommand>
{
    public async Task<Result> Handle(
        SetPersonalInfoCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdentityIdAsync(
            request.IdentityId, cancellationToken);

        if (user is null)
            return Result.Failure(UserErrors.NotFoundByIdentity(request.IdentityId));

        var result = user.SetPersonalInfo(request.DateOfBirth, request.Gender);
        if (result.IsFailure)
            return result;

        if (user.ProfileCompleted && !user.HasRole("Member"))
        {
            var memberRole = await roleRepository.GetByNameAsync("Member", cancellationToken);
            if (memberRole is not null)
            {
                user.AssignRole(memberRole);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

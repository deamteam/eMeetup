using System.Security.Claims;
using eMeetup.Common.Infrastructure.Authentication;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Users.Application.Users.SetPersonalInfo;
using eMeetup.Modules.Users.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Users.Presentation.Users;

internal sealed class SetPersonalInfoEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("users/personal-info", async (
            Request request,
            ClaimsPrincipal claims,
            ISender sender) =>
        {
            var identityId = claims.GetIdentityId();

            var result = await sender.Send(new SetPersonalInfoCommand(
                identityId,
                request.DateOfBirth,
                request.Gender));

            return result.Match(
                () => Results.Ok(new { Message = "Personal info set successfully" }),
                error => ApiResults.Problem(error));
        })
        .RequireAuthorization(Permissions.GetUser)
        .WithTags(Tags.Users);
    }

    internal sealed class Request
    {
        public DateTime DateOfBirth { get; init; }
        public Gender Gender { get; init; }
    }
}

using System.Security.Claims;
using eMeetup.Common.Domain;
using eMeetup.Common.Infrastructure.Authentication;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Users.Application.Users.ManageUserPhotos.DeleteAllUserPhotos;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;


namespace eMeetup.Modules.Users.Presentation.Users;

internal sealed class DeleteAllUserPhotos : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("users/photos", async (ClaimsPrincipal claims, ISender sender) =>
        {
            var userId = claims.GetIdentityId();

            Result result = await sender.Send(new DeleteAllUserPhotosCommand(userId));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.ModifyUser)
        .WithTags(Tags.Users);
    }
}

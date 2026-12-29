using System.Security.Claims;
using eMeetup.Common.Infrastructure.Authentication;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Users.Application.Users.ManageUserPhotos.GetPhotos;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Users.Presentation.Users;

internal sealed class GetUserPhotos : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("users/photos", async (ClaimsPrincipal claims, ISender sender) =>
        {
            var userId = claims.GetUserId();

            // Query Handler должен вызвать IUserPhotoUpdateService.GetPhotoSummaryAsync
            var result = await sender.Send(new GetUserPhotosQuery(userId));

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetUser)
        .WithTags(Tags.Users);
    }
}

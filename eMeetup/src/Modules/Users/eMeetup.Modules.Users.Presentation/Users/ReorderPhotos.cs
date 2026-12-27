using System.Security.Claims;
using eMeetup.Common.Infrastructure.Authentication;
using eMeetup.Common.Presentation.Endpoints;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Users.Application.Users.ManageUserPhotos.ReorderPhoto;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace eMeetup.Modules.Users.Presentation.Users;

internal sealed class ReorderPhotos : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("users/photos/reorder", async (Request request, ClaimsPrincipal claims, ISender sender) =>
        {
            var identity = claims.GetIdentityId();
            var result = await sender.Send(new ReorderPhotosCommand(identity, request.PhotoIds));
            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.ModifyUser)
        .WithTags(Tags.Users);
    }

    internal sealed class Request
    {
        public required List<Guid> PhotoIds { get; init; }
    }
}

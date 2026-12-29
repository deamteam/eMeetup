using System;
using System.Collections.Generic;
using System.Text;
using eMeetup.Common.Presentation.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Routing;
using eMeetup.Common.Domain;
using eMeetup.Common.Presentation.Results;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using eMeetup.Modules.Events.Application.Activities.Queries.SearchActivities;


namespace eMeetup.Modules.Events.Presentation.Activities;

internal sealed class SearchActivitiesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("activities", async (
            Guid? organizerId,
            int? categoryId,
            string? status,
            bool? isPublic,
            DateTime? fromDate,
            DateTime? toDate,
            string? city,
            bool? onlyUpcoming,
            string? sortBy,
            int? page,
            int? pageSize,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<SearchActivitiesResponse> result = await sender.Send(
                new SearchActivitiesQuery(
                    OrganizerId: organizerId,
                    CategoryId: categoryId,
                    Status: status,
                    IsPublic: isPublic,
                    StartDate: fromDate,
                    EndDate: toDate,
                    City: city,
                    OnlyUpcoming: onlyUpcoming,
                    SortBy: sortBy,
                    Page: page ?? 1,
                    PageSize: pageSize ?? 20),
                cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                error => ApiResults.Problem(error));
        })
        .AllowAnonymous()
        .WithTags(Tags.Activities)
        .WithName("SearchActivities")
        .WithSummary("Search activities with filters and pagination")
        .WithDescription("Returns paginated list of activities filtered by organizer, category, status, dates, city, and visibility.");
    }
}

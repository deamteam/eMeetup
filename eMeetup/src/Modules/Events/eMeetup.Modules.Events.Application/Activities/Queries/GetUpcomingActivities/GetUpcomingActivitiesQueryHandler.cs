using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using Dapper;
using eMeetup.Common.Application.Data;
using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetUpcomingActivities;

internal sealed class GetUpcomingActivitiesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetUpcomingActivitiesQuery, IReadOnlyCollection<ActivityListItemResponse>>
{
    public async Task<Result<IReadOnlyCollection<ActivityListItemResponse>>> Handle(
        GetUpcomingActivitiesQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

            var parameters = new
            {
                CategoryId = request.CategoryId,
                City = request.City,
                Limit = Math.Clamp(request.Limit, 1, 100)
            };

            var sql =
                $"""
                 SELECT
                     {ActivityListRowSql.SelectColumns}
                 FROM events.activities a
                 INNER JOIN events.activity_categories c ON c.id = a.category_id
                 WHERE
                    a.status = 1 AND
                    a.is_public = true AND
                    a.start_time >= NOW() AND
                    (@CategoryId::int IS NULL OR a.category_id = @CategoryId) AND
                    (@City::text IS NULL OR a.location->>'city' ILIKE '%' || @City || '%')
                 ORDER BY a.start_time
                 LIMIT @Limit
                 """;

            var rows = (await connection.QueryAsync<ActivityListRow>(sql, parameters)).AsList();

            return Result.Success<IReadOnlyCollection<ActivityListItemResponse>>(
                rows.Select(r => r.ToResponse()).ToList());
        }
        catch (Exception ex)
        {
            return Result.Failure<IReadOnlyCollection<ActivityListItemResponse>>(
                Error.Failure("Activities.GetUpcomingFailed", $"Failed: {ex.Message}"));
        }
    }
}

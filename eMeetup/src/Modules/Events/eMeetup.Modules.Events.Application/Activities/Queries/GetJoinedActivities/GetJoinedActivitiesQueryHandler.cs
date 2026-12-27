using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using Dapper;
using eMeetup.Common.Application.Data;
using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;
using eMeetup.Modules.Events.Domain.Activities;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetJoinedActivities;

internal sealed class GetJoinedActivitiesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetJoinedActivitiesQuery, SearchActivitiesResponse>
{
    private const int MaxPageSize = 100;

    public async Task<Result<SearchActivitiesResponse>> Handle(
        GetJoinedActivitiesQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var page = Math.Max(1, request.Page);
            var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);

            var parameters = new JoinedActivitiesParameters(
                UserId: request.UserId,
                RsvpStatus: ParseEnum<RsvpStatus>(request.RsvpStatus),
                OnlyUpcoming: request.OnlyUpcoming,
                PageSize: pageSize,
                Skip: (page - 1) * pageSize);

            await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

            IReadOnlyCollection<ActivityListItemResponse> activities =
                await GetActivitiesAsync(connection, parameters);

            int totalCount = await CountActivitiesAsync(connection, parameters);

            return new SearchActivitiesResponse
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Activities = activities
            };
        }
        catch (Exception ex)
        {
            return Result.Failure<SearchActivitiesResponse>(
                Error.Failure("Activities.GetJoinedFailed", $"Failed to get joined activities: {ex.Message}"));
        }
    }

    // ================================================================
    // === GET ACTIVITIES ===
    // ================================================================
    private static async Task<IReadOnlyCollection<ActivityListItemResponse>> GetActivitiesAsync(
        DbConnection connection,
        JoinedActivitiesParameters parameters)
    {
        var sql =
            $"""
             SELECT
                 {ActivityListRowSql.SelectColumns}
             FROM events.activities a
             INNER JOIN events.activity_categories c ON c.id = a.category_id
             INNER JOIN events.activity_participants p ON p.activity_id = a.id
             WHERE
                p.user_id = @UserId AND
                (@RsvpStatus::int IS NULL OR p.rsvp_status = @RsvpStatus) AND
                (@OnlyUpcoming::boolean IS NULL OR (@OnlyUpcoming = true AND a.start_time >= NOW()))
             ORDER BY a.start_time
             OFFSET @Skip
             LIMIT @PageSize
             """;

        var rows = (await connection.QueryAsync<ActivityListRow>(sql, parameters)).AsList();

        return rows.Select(r => r.ToResponse()).ToList();
    }

    // ================================================================
    // === COUNT ===
    // ================================================================
    private static async Task<int> CountActivitiesAsync(
        DbConnection connection,
        JoinedActivitiesParameters parameters)
    {
        const string sql =
            """
            SELECT COUNT(*)
            FROM events.activities a
            INNER JOIN events.activity_participants p ON p.activity_id = a.id
            WHERE
               p.user_id = @UserId AND
               (@RsvpStatus::int IS NULL OR p.rsvp_status = @RsvpStatus) AND
               (@OnlyUpcoming::boolean IS NULL OR (@OnlyUpcoming = true AND a.start_time >= NOW()))
            """;

        return await connection.ExecuteScalarAsync<int>(sql, parameters);
    }

    // ================================================================
    // === HELPERS ===
    // ================================================================
    private static int? ParseEnum<TEnum>(string? value) where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return Enum.TryParse<TEnum>(value, true, out var parsed)
            ? Convert.ToInt32(parsed)
            : null;
    }

    // ================================================================
    // === PARAMETERS ===
    // ================================================================
    private sealed record JoinedActivitiesParameters(
        Guid UserId,
        int? RsvpStatus,
        bool? OnlyUpcoming,
        int PageSize,
        int Skip);
}

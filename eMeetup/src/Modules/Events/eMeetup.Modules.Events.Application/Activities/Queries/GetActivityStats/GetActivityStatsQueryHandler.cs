using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using Dapper;
using eMeetup.Common.Application.Data;
using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Domain.Activities;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetActivityStats;

internal sealed class GetActivityStatsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetActivityStatsQuery, ActivityStatsResponse>
{
    public async Task<Result<ActivityStatsResponse>> Handle(
        GetActivityStatsQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

            const string sql =
                $"""
                 SELECT
                     a.id AS {nameof(ActivityStatsResponse.ActivityId)},
                     COUNT(p.id) AS {nameof(ActivityStatsResponse.TotalParticipants)},
                     COUNT(p.id) FILTER (WHERE p.rsvp_status = 2) AS {nameof(ActivityStatsResponse.Accepted)},
                     COUNT(p.id) FILTER (WHERE p.rsvp_status = 3) AS {nameof(ActivityStatsResponse.Declined)},
                     COUNT(p.id) FILTER (WHERE p.rsvp_status = 4) AS {nameof(ActivityStatsResponse.Maybe)},
                     COUNT(p.id) FILTER (WHERE p.rsvp_status = 1) AS {nameof(ActivityStatsResponse.Pending)},
                     COUNT(p.id) FILTER (WHERE p.rsvp_status = 5) AS {nameof(ActivityStatsResponse.Waitlisted)},
                     COUNT(p.id) FILTER (WHERE p.rsvp_status = 6) AS {nameof(ActivityStatsResponse.Cancelled)},
                     COUNT(p.id) FILTER (WHERE p.attendance_status = 2) AS {nameof(ActivityStatsResponse.Attended)},
                     COUNT(p.id) FILTER (WHERE p.attendance_status = 3) AS {nameof(ActivityStatsResponse.NoShow)},
                     COUNT(p.id) FILTER (WHERE p.attendance_status = 4) AS {nameof(ActivityStatsResponse.Late)},
                     COUNT(p.id) FILTER (WHERE p.attendance_status = 5) AS {nameof(ActivityStatsResponse.LeftEarly)},
                     a.max_participants AS {nameof(ActivityStatsResponse.MaxParticipants)},
                     (a.max_participants IS NOT NULL AND COUNT(p.id) FILTER (WHERE p.rsvp_status = 2) >= a.max_participants) AS {nameof(ActivityStatsResponse.IsFull)},
                     GREATEST(0, COALESCE(a.max_participants, 0) - COUNT(p.id) FILTER (WHERE p.rsvp_status = 2)) AS {nameof(ActivityStatsResponse.AvailableSlots)}
                 FROM events.activities a
                 LEFT JOIN events.activity_participants p ON p.activity_id = a.id
                 WHERE a.id = @ActivityId
                 GROUP BY a.id, a.max_participants
                 """;

            var stats = await connection.QuerySingleOrDefaultAsync<ActivityStatsResponse>(
                sql,
                new { request.ActivityId });

            if (stats is null)
                return Result.Failure<ActivityStatsResponse>(ActivityErrors.NotFound(request.ActivityId));

            return Result.Success(stats);
        }
        catch (Exception ex)
        {
            return Result.Failure<ActivityStatsResponse>(
                Error.Failure("Activities.GetStatsFailed", $"Failed to get stats: {ex.Message}"));
        }
    }
}

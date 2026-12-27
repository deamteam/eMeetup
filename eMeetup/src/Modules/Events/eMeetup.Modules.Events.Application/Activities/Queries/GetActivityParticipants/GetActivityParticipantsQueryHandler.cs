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

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetActivityParticipants;

internal sealed class GetActivityParticipantsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetActivityParticipantsQuery, IReadOnlyCollection<ParticipantResponse>>
{
    public async Task<Result<IReadOnlyCollection<ParticipantResponse>>> Handle(
        GetActivityParticipantsQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

            const string existsSql = "SELECT COUNT(*) FROM events.activities WHERE id = @ActivityId";
            int exists = await connection.ExecuteScalarAsync<int>(existsSql, new { request.ActivityId });
            if (exists == 0)
                return Result.Failure<IReadOnlyCollection<ParticipantResponse>>(
                    ActivityErrors.NotFound(request.ActivityId));

            var parameters = new
            {
                request.ActivityId,
                RsvpStatus = ParseEnum<RsvpStatus>(request.RsvpStatus),
                Role = ParseEnum<ParticipantRole>(request.Role)
            };

            const string sql =
                $"""
                 SELECT
                     p.id AS {nameof(ParticipantResponse.Id)},
                     p.user_id AS {nameof(ParticipantResponse.UserId)},
                     p.user_display_name AS {nameof(ParticipantResponse.UserDisplayName)},
                     p.user_avatar_url AS {nameof(ParticipantResponse.UserAvatarUrl)},
                     p.rsvp_status AS {nameof(ParticipantResponse.RsvpStatus)},
                     p.role AS {nameof(ParticipantResponse.Role)},
                     p.attendance_status AS {nameof(ParticipantResponse.AttendanceStatus)},
                     p.plus_one_count AS {nameof(ParticipantResponse.PlusOneCount)},
                     p.message AS {nameof(ParticipantResponse.Message)},
                     p.joined_at AS {nameof(ParticipantResponse.JoinedAt)},
                     p.responded_at AS {nameof(ParticipantResponse.RespondedAt)},
                     p.checked_in_at AS {nameof(ParticipantResponse.CheckedInAt)}
                 FROM events.activity_participants p
                 WHERE
                    p.activity_id = @ActivityId AND
                    (@RsvpStatus::int IS NULL OR p.rsvp_status = @RsvpStatus) AND
                    (@Role::int IS NULL OR p.role = @Role)
                 ORDER BY p.role, p.joined_at
                 """;

            List<ParticipantResponse> participants =
                (await connection.QueryAsync<ParticipantResponse>(sql, parameters)).AsList();

            return Result.Success<IReadOnlyCollection<ParticipantResponse>>(participants);
        }
        catch (Exception ex)
        {
            return Result.Failure<IReadOnlyCollection<ParticipantResponse>>(
                Error.Failure("Activities.GetParticipantsFailed", $"Failed to get participants: {ex.Message}"));
        }
    }

    private static int? ParseEnum<TEnum>(string? value) where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return Enum.TryParse<TEnum>(value, true, out var parsed) ? Convert.ToInt32(parsed) : null;
    }
}

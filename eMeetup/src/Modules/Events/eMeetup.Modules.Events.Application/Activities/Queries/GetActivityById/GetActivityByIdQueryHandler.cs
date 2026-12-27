using System.Data.Common;
using System.Text.Json;
using Dapper;
using eMeetup.Common.Application.Data;
using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;
using eMeetup.Modules.Events.Domain.Activities;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetActivityById;

internal sealed class GetActivityByIdQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetActivityByIdQuery, ActivityResponse>
{
    public async Task<Result<ActivityResponse>> Handle(
        GetActivityByIdQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

            const string activitySql =
                $"""
                 SELECT
                     a.id                                   AS Id,
                     a.organizer_id                         AS OrganizerId,
                     a.organizer_name                       AS OrganizerName,
                     a.organizer_avatar_url                 AS OrganizerAvatarUrl,
                     a.template_id                          AS TemplateId,
                     a.title                                AS Title,
                     a.description                          AS Description,
                     a.icon                                 AS Icon,
                     a.color                                AS Color,
                     a.category_id                          AS CategoryId,
                     c.name                                 AS CategoryName,

                     a.location->>'name'                    AS LocationName,
                     a.location->>'address'                 AS LocationAddress,
                     a.location->>'city'                    AS LocationCity,
                     a.location->>'country'                 AS LocationCountry,
                     (a.location->>'lat')::double precision AS LocationLat,
                     (a.location->>'lng')::double precision AS LocationLng,
                     a.location->>'place_id'                AS LocationPlaceId,
                     a.location->>'description'             AS LocationDescription,
                     a.location->>'meeting_point'           AS LocationMeetingPoint,

                     a.start_time                           AS StartTime,
                     a.end_time                             AS EndTime,
                     a.max_participants                     AS MaxParticipants,
                     a.min_participants                     AS MinParticipants,
                     a.current_participants_count           AS CurrentParticipantsCount,
                     (a.max_participants IS NOT NULL
                         AND a.current_participants_count >= a.max_participants) AS IsFull,
                     a.status                               AS Status,
                     a.cancellation_reason                  AS CancellationReason,
                     a.is_public                            AS IsPublic,
                     a.requires_approval                    AS RequiresApproval,
                     a.created_at                           AS CreatedAt,
                     a.updated_at                           AS UpdatedAt,
                     a.cancelled_at                         AS CancelledAt,
                     a.completed_at                         AS CompletedAt
                 FROM events.activities a
                 INNER JOIN events.activity_categories c ON c.id = a.category_id
                 WHERE a.id = @ActivityId
                 """;

            var row = await connection.QuerySingleOrDefaultAsync<ActivityRow>(
                activitySql,
                new { request.ActivityId });

            if (row is null)
                return Result.Failure<ActivityResponse>(ActivityErrors.NotFound(request.ActivityId));

            const string participantsSql =
                $"""
                 SELECT
                     p.id                       AS Id,
                     p.user_id                  AS UserId,
                     p.user_display_name        AS UserDisplayName,
                     p.user_avatar_url          AS UserAvatarUrl,
                     p.rsvp_status              AS RsvpStatus,
                     p.role                     AS Role,
                     p.attendance_status        AS AttendanceStatus,
                     p.plus_one_count           AS PlusOneCount,
                     p.message                  AS Message,
                     p.joined_at                AS JoinedAt,
                     p.responded_at             AS RespondedAt,
                     p.checked_in_at            AS CheckedInAt
                 FROM events.activity_participants p
                 WHERE p.activity_id = @ActivityId
                 ORDER BY p.role, p.joined_at
                 """;

            List<ParticipantResponse> participants = (await connection.QueryAsync<ParticipantResponse>(
                participantsSql,
                new { request.ActivityId })).AsList();

            var accepted = participants.Count(p => p.RsvpStatus == 2);
            var waitlist = participants.Count(p => p.RsvpStatus == 5);
            var maybe = participants.Count(p => p.RsvpStatus == 4);
            var pending = participants.Count(p => p.RsvpStatus == 1);

            var response = row.ToResponse(
                acceptedCount: accepted,
                waitlistCount: waitlist,
                maybeCount: maybe,
                pendingCount: pending,
                participants: participants);

            return Result.Success(response);
        }
        catch (Exception ex)
        {
            return Result.Failure<ActivityResponse>(
                Error.Failure("Activities.GetByIdFailed", $"Failed to get activity: {ex.Message}"));
        }
    }

    // ================================================================
    // === ROW (SQL → DTO) ===
    // ================================================================
    private sealed record ActivityRow
    {
        public Guid Id { get; init; }
        public Guid OrganizerId { get; init; }
        public string OrganizerName { get; init; } = string.Empty;
        public string? OrganizerAvatarUrl { get; init; }
        public Guid? TemplateId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string? Icon { get; init; }
        public string? Color { get; init; }
        public int CategoryId { get; init; }
        public string CategoryName { get; init; } = string.Empty;

        public string? LocationName { get; init; }
        public string? LocationAddress { get; init; }
        public string? LocationCity { get; init; }
        public string? LocationCountry { get; init; }
        public double? LocationLat { get; init; }
        public double? LocationLng { get; init; }
        public string? LocationPlaceId { get; init; }
        public string? LocationDescription { get; init; }
        public string? LocationMeetingPoint { get; init; }

        public DateTimeOffset StartTime { get; init; }
        public DateTimeOffset EndTime { get; init; }
        public int? MaxParticipants { get; init; }
        public int? MinParticipants { get; init; }
        public int CurrentParticipantsCount { get; init; }
        public bool IsFull { get; init; }
        public int Status { get; init; }
        public string? CancellationReason { get; init; }
        public bool IsPublic { get; init; }
        public bool RequiresApproval { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public DateTimeOffset? UpdatedAt { get; init; }
        public DateTimeOffset? CancelledAt { get; init; }
        public DateTimeOffset? CompletedAt { get; init; }

        public ActivityResponse ToResponse(
            int acceptedCount,
            int waitlistCount,
            int maybeCount,
            int pendingCount,
            IReadOnlyCollection<ParticipantResponse> participants) => new()
            {
                Id = Id,
                OrganizerId = OrganizerId,
                OrganizerName = OrganizerName,
                OrganizerAvatarUrl = OrganizerAvatarUrl,
                TemplateId = TemplateId,
                Title = Title,
                Description = Description,
                Icon = Icon,
                Color = Color,
                CategoryId = CategoryId,
                CategoryName = CategoryName,
                Location = new LocationResponse
                {
                    Name = LocationName ?? string.Empty,
                    Address = LocationAddress,
                    City = LocationCity,
                    Country = LocationCountry,
                    Lat = LocationLat,
                    Lng = LocationLng,
                    PlaceId = LocationPlaceId,
                    Description = LocationDescription,
                    MeetingPoint = LocationMeetingPoint
                },
                StartTime = StartTime,
                EndTime = EndTime,
                MaxParticipants = MaxParticipants,
                MinParticipants = MinParticipants,
                CurrentParticipantsCount = CurrentParticipantsCount,
                AcceptedCount = acceptedCount,
                WaitlistCount = waitlistCount,
                MaybeCount = maybeCount,
                PendingCount = pendingCount,
                IsFull = IsFull,
                Status = Status,
                CancellationReason = CancellationReason,
                IsPublic = IsPublic,
                RequiresApproval = RequiresApproval,
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt,
                CancelledAt = CancelledAt,
                CompletedAt = CompletedAt,
                Participants = participants
            };
    }
}

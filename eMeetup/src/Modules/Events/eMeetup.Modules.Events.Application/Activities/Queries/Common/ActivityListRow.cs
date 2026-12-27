namespace eMeetup.Modules.Events.Application.Activities.Queries.Common;

internal sealed record ActivityListRow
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

    // Location (jsonb)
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

    public ActivityListItemResponse ToResponse() => new()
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
        IsFull = IsFull,
        Status = Status,
        CancellationReason = CancellationReason,
        IsPublic = IsPublic,
        RequiresApproval = RequiresApproval,
        CreatedAt = CreatedAt,
        UpdatedAt = UpdatedAt,
        CancelledAt = CancelledAt,
        CompletedAt = CompletedAt
    };
}

internal static class ActivityListRowSql
{
    public const string SelectColumns =
        $"""
             a.id                                   AS {nameof(ActivityListRow.Id)},
             a.organizer_id                         AS {nameof(ActivityListRow.OrganizerId)},
             a.organizer_name                       AS {nameof(ActivityListRow.OrganizerName)},
             a.organizer_avatar_url                 AS {nameof(ActivityListRow.OrganizerAvatarUrl)},
             a.template_id                          AS {nameof(ActivityListRow.TemplateId)},
             a.title                                AS {nameof(ActivityListRow.Title)},
             a.description                          AS {nameof(ActivityListRow.Description)},
             a.icon                                 AS {nameof(ActivityListRow.Icon)},
             a.color                                AS {nameof(ActivityListRow.Color)},
             a.category_id                          AS {nameof(ActivityListRow.CategoryId)},
             c.name                                 AS {nameof(ActivityListRow.CategoryName)},

             a.location->>'name'                    AS {nameof(ActivityListRow.LocationName)},
             a.location->>'address'                 AS {nameof(ActivityListRow.LocationAddress)},
             a.location->>'city'                    AS {nameof(ActivityListRow.LocationCity)},
             a.location->>'country'                 AS {nameof(ActivityListRow.LocationCountry)},
             (a.location->>'lat')::double precision AS {nameof(ActivityListRow.LocationLat)},
             (a.location->>'lng')::double precision AS {nameof(ActivityListRow.LocationLng)},
             a.location->>'place_id'                AS {nameof(ActivityListRow.LocationPlaceId)},
             a.location->>'description'             AS {nameof(ActivityListRow.LocationDescription)},
             a.location->>'meeting_point'           AS {nameof(ActivityListRow.LocationMeetingPoint)},

             a.start_time                           AS {nameof(ActivityListRow.StartTime)},
             a.end_time                             AS {nameof(ActivityListRow.EndTime)},
             a.max_participants                     AS {nameof(ActivityListRow.MaxParticipants)},
             a.min_participants                     AS {nameof(ActivityListRow.MinParticipants)},
             a.current_participants_count           AS {nameof(ActivityListRow.CurrentParticipantsCount)},
             (a.max_participants IS NOT NULL
                 AND a.current_participants_count >= a.max_participants) AS {nameof(ActivityListRow.IsFull)},
             a.status                               AS {nameof(ActivityListRow.Status)},
             a.cancellation_reason                  AS {nameof(ActivityListRow.CancellationReason)},
             a.is_public                            AS {nameof(ActivityListRow.IsPublic)},
             a.requires_approval                    AS {nameof(ActivityListRow.RequiresApproval)},
             a.created_at                           AS {nameof(ActivityListRow.CreatedAt)},
             a.updated_at                           AS {nameof(ActivityListRow.UpdatedAt)},
             a.cancelled_at                         AS {nameof(ActivityListRow.CancelledAt)},
             a.completed_at                         AS {nameof(ActivityListRow.CompletedAt)}
        """;
}

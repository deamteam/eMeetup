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

namespace eMeetup.Modules.Events.Application.Activities.Queries.SearchActivities;

internal sealed class SearchActivitiesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<SearchActivitiesQuery, SearchActivitiesResponse>
{
    private const int MaxPageSize = 100;

    public async Task<Result<SearchActivitiesResponse>> Handle(
        SearchActivitiesQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var page = Math.Max(1, request.Page);
            var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);

            var parameters = new SearchActivitiesParameters(
                OrganizerId: request.OrganizerId,
                CategoryId: request.CategoryId,
                Status: ParseStatus(request.Status),
                IsPublic: request.IsPublic,
                StartDate: request.StartDate,
                EndDate: request.EndDate,
                City: request.City,
                OnlyUpcoming: request.OnlyUpcoming,
                PageSize: pageSize,
                Skip: (page - 1) * pageSize);

            await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

            IReadOnlyCollection<ActivityListItemResponse> activities =
                await GetActivitiesAsync(connection, parameters, request.SortBy);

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
                Error.Failure("Activities.SearchFailed", $"Search failed: {ex.Message}"));
        }
    }

    // ================================================================
    // === GET ACTIVITIES ===
    // ================================================================
    private static async Task<IReadOnlyCollection<ActivityListItemResponse>> GetActivitiesAsync(
        DbConnection connection,
        SearchActivitiesParameters parameters,
        string? sortBy)
    {
        var orderBy = sortBy?.ToLowerInvariant() switch
        {
            "createdat" => "a.created_at DESC",
            "title" => "a.title ASC",
            _ => "a.start_time ASC"
        };

        var sql =
            $"""
             SELECT
                 {ActivityListRowSql.SelectColumns}
             FROM events.activities a
             INNER JOIN events.activity_categories c ON c.id = a.category_id
             WHERE
                (@OrganizerId::uuid IS NULL OR a.organizer_id = @OrganizerId) AND
                (@CategoryId::int IS NULL OR a.category_id = @CategoryId) AND
                (@Status::int IS NULL OR a.status = @Status) AND
                (@IsPublic::boolean IS NULL OR a.is_public = @IsPublic) AND
                (@StartDate::timestamptz IS NULL OR a.start_time >= @StartDate) AND
                (@EndDate::timestamptz IS NULL OR a.start_time <= @EndDate) AND
                (@City::text IS NULL OR a.location->>'city' ILIKE '%' || @City || '%') AND
                (@OnlyUpcoming::boolean IS NULL OR (@OnlyUpcoming = true AND a.start_time >= NOW() AND a.status = 1))
             ORDER BY {orderBy}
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
        SearchActivitiesParameters parameters)
    {
        const string sql =
            """
            SELECT COUNT(*)
            FROM events.activities a
            WHERE
               (@OrganizerId::uuid IS NULL OR a.organizer_id = @OrganizerId) AND
               (@CategoryId::int IS NULL OR a.category_id = @CategoryId) AND
               (@Status::int IS NULL OR a.status = @Status) AND
               (@IsPublic::boolean IS NULL OR a.is_public = @IsPublic) AND
               (@StartDate::timestamptz IS NULL OR a.start_time >= @StartDate) AND
               (@EndDate::timestamptz IS NULL OR a.start_time <= @EndDate) AND
               (@City::text IS NULL OR a.location->>'city' ILIKE '%' || @City || '%') AND
               (@OnlyUpcoming::boolean IS NULL OR (@OnlyUpcoming = true AND a.start_time >= NOW() AND a.status = 1))
            """;

        return await connection.ExecuteScalarAsync<int>(sql, parameters);
    }

    // ================================================================
    // === HELPERS ===
    // ================================================================
    private static int? ParseStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return null;

        return Enum.TryParse<ActivityStatus>(status, true, out var parsed)
            ? (int)parsed
            : null;
    }

    // ================================================================
    // === PARAMETERS ===
    // ================================================================
    private sealed record SearchActivitiesParameters(
        Guid? OrganizerId,
        int? CategoryId,
        int? Status,
        bool? IsPublic,
        DateTimeOffset? StartDate,
        DateTimeOffset? EndDate,
        string? City,
        bool? OnlyUpcoming,
        int PageSize,
        int Skip);

    // ================================================================
    // === ROW (SQL → DTO) ===
    // ================================================================
    private sealed record ActivityListRow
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
}

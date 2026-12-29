using System;
using System.Collections.Generic;
using System.Text;
using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;

namespace eMeetup.Modules.Events.Application.Activities.Queries.SearchActivities;

public sealed record SearchActivitiesQuery(
    Guid? OrganizerId,
    int? CategoryId,
    string? Status,
    bool? IsPublic,
    DateTime? StartDate,
    DateTime? EndDate,
    string? City,
    bool? OnlyUpcoming,
    string? SortBy,
    int Page,
    int PageSize) : IQuery<SearchActivitiesResponse>;

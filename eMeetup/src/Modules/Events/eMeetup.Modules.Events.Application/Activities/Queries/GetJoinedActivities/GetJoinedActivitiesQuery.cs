using System;
using System.Collections.Generic;
using System.Text;
using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;
using MediatR;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetJoinedActivities;

public sealed record GetJoinedActivitiesQuery : IQuery<SearchActivitiesResponse>
{
    public Guid UserId { get; init; }
    public string? RsvpStatus { get; init; }
    public bool? OnlyUpcoming { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

using System;
using System.Collections.Generic;
using System.Text;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetActivityStats;

public sealed record ActivityStatsResponse
{
    public Guid ActivityId { get; init; }
    public int TotalParticipants { get; init; }
    public int Accepted { get; init; }
    public int Declined { get; init; }
    public int Maybe { get; init; }
    public int Pending { get; init; }
    public int Waitlisted { get; init; }
    public int Cancelled { get; init; }
    public int Attended { get; init; }
    public int NoShow { get; init; }
    public int Late { get; init; }
    public int LeftEarly { get; init; }
    public int? MaxParticipants { get; init; }
    public bool IsFull { get; init; }
    public int AvailableSlots { get; init; }
}

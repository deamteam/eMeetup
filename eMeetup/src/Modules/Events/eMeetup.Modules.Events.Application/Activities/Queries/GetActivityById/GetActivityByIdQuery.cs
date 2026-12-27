using System;
using System.Collections.Generic;
using System.Text;
using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Events.Application.Activities.Queries.Common;

namespace eMeetup.Modules.Events.Application.Activities.Queries.GetActivityById;

public sealed record GetActivityByIdQuery : IQuery<ActivityResponse>
{
    public Guid ActivityId { get; init; }
}

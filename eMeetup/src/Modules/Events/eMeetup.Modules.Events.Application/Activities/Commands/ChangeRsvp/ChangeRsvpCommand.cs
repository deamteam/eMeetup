using System;
using System.Collections.Generic;
using System.Text;
using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Events.Domain.Activities;

namespace eMeetup.Modules.Events.Application.Activities.Commands.ChangeRsvp;

public sealed record ChangeRsvpCommand : ICommand
{
    public Guid ActivityId { get; init; }
    public Guid UserId { get; init; }
    public RsvpStatus RsvpStatus { get; init; }
    public string? Message { get; init; }
}

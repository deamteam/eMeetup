namespace eMeetup.Modules.Events.Application.Activities.Queries.Common;

public sealed record LocationResponse
{
    public string Name { get; init; } = string.Empty;
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public double? Lat { get; init; }
    public double? Lng { get; init; }
    public string? PlaceId { get; init; }   //ID из Google/Yandex Maps
    public string? Description { get; init; }
    public string? MeetingPoint { get; init; }  //У входа в бассейн, возле турникетов
}

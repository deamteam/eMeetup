using eMeetup.Common.Application.Messaging;

namespace eMeetup.Modules.Users.Application.Users.ManageUserPhotos.DeleteAllUserPhotos;

public sealed record DeleteAllUserPhotosCommand(Guid UserId) : ICommand;

using System;
using System.Collections.Generic;
using System.Text;
using eMeetup.Common.Application.Messaging;
using eMeetup.Modules.Users.Domain.Interfaces.Services;

namespace eMeetup.Modules.Users.Application.Users.ManageUserPhotos.GetPhotos;

public sealed record GetUserPhotosQuery(Guid UserId) : IQuery<PhotoSummary>;

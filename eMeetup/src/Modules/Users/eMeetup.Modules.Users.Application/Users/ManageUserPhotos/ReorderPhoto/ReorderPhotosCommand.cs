using System;
using System.Collections.Generic;
using System.Text;
using eMeetup.Common.Application.Messaging;

namespace eMeetup.Modules.Users.Application.Users.ManageUserPhotos.ReorderPhoto;

public sealed record ReorderPhotosCommand(Guid IdentityId, List<Guid> PhotoIds) : ICommand;


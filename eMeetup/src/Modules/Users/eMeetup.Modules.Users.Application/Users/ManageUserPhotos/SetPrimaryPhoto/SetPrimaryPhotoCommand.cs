using System;
using System.Collections.Generic;
using System.Text;
using eMeetup.Common.Application.Messaging;

namespace eMeetup.Modules.Users.Application.Users.ManageUserPhotos.SetPrimaryPhoto;

public sealed record SetPrimaryPhotoCommand(Guid IdentityId, Guid PhotoId) : ICommand;

using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Domain.Tags;
using eMeetup.Modules.Users.Domain.UserInterests;

namespace eMeetup.Modules.Users.Domain.Users;

/// <summary>
/// Пользователь системы — агрегатный корень модуля Users.
/// </summary>
public sealed class User : Entity
{
    // ================================================================
    // === PRIVATE FIELDS ===
    // ================================================================
    private readonly List<Role> _roles = new();
    private readonly List<UserPhoto> _photos = new();
    private readonly List<UserInterest> _interests = new();

    private User() { }

    // Constructor for basic user registration(required fields only)
    private User(string email, string userName, Guid identityId)
    {
        Id = Guid.NewGuid();
        Email = email;
        UserName = userName;
        IdentityId = identityId;
        Status = UserStatus.Active;
        CreatedAt = DateTime.UtcNow;
        LastActive = DateTime.UtcNow;
    }

    // ================================================================
    // === IDENTITY / BASIC ===
    // ================================================================
    public Guid Id { get; private set; }
    public Guid IdentityId { get; private set; }
    public string Email { get; private set; } = null!;
    public string UserName { get; private set; } = null!;

    // ================================================================
    // === PROFILE ===
    // ================================================================
    public DateTime? DateOfBirth { get; private set; }
    public Gender? Gender { get; private set; }
    public string? Locality { get; private set; }
    public string? Street { get; private set; }
    public string? Bio { get; private set; }

    /// <summary>Ссылка на аватар пользователя (snapshot-friendly).</summary>
    public string? AvatarUrl { get; private set; }

    // ================================================================
    // === PROFILE COMPLETENESS ===
    // ================================================================
    /// <summary>
    /// Профиль заполнен, если установлены <see cref="DateOfBirth"/> и <see cref="Gender"/>.
    /// </summary>
    public bool ProfileCompleted { get; private set; }

    /// <summary>
    /// <c>true</c>, если <see cref="DateOfBirth"/> и <see cref="Gender"/> уже установлены
    /// и не могут быть изменены пользователем.
    /// </summary>
    public bool PersonalInfoLocked => DateOfBirth.HasValue && Gender.HasValue;

    // ================================================================
    // === STATUS / TIMESTAMPS ===
    // ================================================================
    public UserStatus Status { get; private set; } = UserStatus.Active;
    public DateTime? CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? LastActive { get; private set; }

    // ================================================================
    // === NAVIGATION ===
    // ================================================================
    public IReadOnlyCollection<UserPhoto> Photos => _photos.AsReadOnly();
    public IReadOnlyCollection<UserInterest> Interests => _interests.AsReadOnly();
    public IReadOnlyCollection<Role> Roles => _roles.AsReadOnly();

    // ================================================================
    // === FACTORY ===
    // ================================================================

    /// <summary>
    /// Базовая регистрация — только поля, необходимые для identity.
    /// </summary>
    public static Result<User> Create(string email, string userName, Guid identityId)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure<User>(UserErrors.InvalidEmail);

        if (string.IsNullOrWhiteSpace(userName))
            return Result.Failure<User>(UserErrors.InvalidUsername);

        if (identityId == Guid.Empty)
            return Result.Failure<User>(UserErrors.InvalidIdentityId);

        var user = new User(
            email.Trim().ToLowerInvariant(),
            userName.Trim(),
            identityId);

        user.Raise(new UserRegisteredDomainEvent(user.Id, identityId));

        return Result.Success(user);
    }

    // ================================================================
    // === PERSONAL INFO (SET ONCE) ===
    // ================================================================

    /// <summary>
    /// Устанавливает <see cref="DateOfBirth"/> и <see cref="Gender"/>.
    /// Можно вызвать только один раз — после этого поля заблокированы.
    /// </summary>
    public Result SetPersonalInfo(DateTime dateOfBirth, Gender gender)
    {
        if (PersonalInfoLocked)
            return Result.Failure(UserErrors.PersonalInfoAlreadySet);

        if (!IsValidAge(dateOfBirth))
            return Result.Failure(UserErrors.InvalidDateOfBirth);

        if (!Enum.IsDefined(typeof(Gender), gender))
            return Result.Failure(UserErrors.InvalidGender);

        DateOfBirth = dateOfBirth;
        Gender = gender;
        Touch();

        RecalculateProfileCompleteness();

#pragma warning disable S125
        //Raise(new UserPersonalInfoSetDomainEvent(Id, dateOfBirth, gender));
#pragma warning restore S125
        return Result.Success();

    }

    // ================================================================
    // === PROFILE UPDATES ===
    // ================================================================

    public Result UpdateBio(string? bio)
    {
        if (bio?.Length > 500)
            return Result.Failure(UserErrors.BioTooLong);

        Bio = bio?.Trim();
        Touch();
        return Result.Success();
    }

    public Result UpdateLocality(string? locality)
    {
        if (locality?.Length > 100)
            return Result.Failure(UserErrors.LocalityTooLong);

        Locality = locality?.Trim();
        Touch();
        return Result.Success();
    }

    public Result UpdateStreet(string? street)
    {
        if (street?.Length > 200)
            return Result.Failure(UserErrors.StreetTooLong);

        Street = street?.Trim();
        Touch();
        return Result.Success();
    }

    /// <summary>
    /// Обновляет ссылку на аватар. Передайте <c>null</c> или пустую строку, чтобы сбросить.
    /// </summary>
    public Result UpdateAvatarUri(string? avatarUrl)
    {
        AvatarUrl = string.IsNullOrWhiteSpace(avatarUrl) ? null : avatarUrl.Trim();
        Touch();
        Raise(new UserProfileUpdatedDomainEvent(Id, AvatarUrl));
        return Result.Success();
    }

    public Result UpdateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure(UserErrors.InvalidEmail);

        Email = email.Trim().ToLowerInvariant();
        Touch();
        return Result.Success();
    }

    public Result UpdateUserName(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return Result.Failure(UserErrors.InvalidUsername);

        UserName = userName.Trim();
        Touch();
        return Result.Success();
    }

    // ================================================================
    // === ROLES ===
    // ================================================================

    public Result AssignRole(Role role)
    {
        if (role is null)
            return Result.Failure(UserErrors.InvalidRole);

        // Уже есть — идемпотентно
        if (_roles.Any(r => r.Name == role.Name))
            return Result.Success();

        _roles.Add(role);
        Touch();
        return Result.Success();
    }

    public Result RemoveRole(Role role)
    {
        if (role is null)
            return Result.Failure(UserErrors.InvalidRole);

        var existing = _roles.FirstOrDefault(r => r.Name == role.Name);
        if (existing is null)
            return Result.Success(); // Нет — не ошибка

        _roles.Remove(existing);
        Touch();
        return Result.Success();
    }

    public Result ReplaceRoles(IEnumerable<Role> roles)
    {
        if (roles is null)
            return Result.Failure(UserErrors.InvalidRole);

        _roles.Clear();

        foreach (var role in roles)
        {
            if (role is null) continue;
            if (_roles.Any(r => r.Name == role.Name)) continue;

            _roles.Add(role);
        }

        Touch();
        return Result.Success();
    }

    public bool HasRole(string roleName) =>
        _roles.Any(r => r.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase));

    // ================================================================
    // === INTERESTS ===
    // ================================================================

    public Result AddInterest(Tag tag)
    {
        if (tag is null)
            return Result.Failure(TagErrors.NotFound);

        if (_interests.Any(ui => ui.TagId == tag.Id))
            return Result.Failure(UserInterestErrors.InterestAlreadyAdded);

        var userInterest = UserInterest.Create(Id, tag.Id).Value;
        _interests.Add(userInterest);
        Touch();
        return Result.Success();
    }

    public Result RemoveInterest(Guid tagId)
    {
        var userInterest = _interests.FirstOrDefault(i => i.TagId == tagId);
        if (userInterest is null)
            return Result.Failure(UserInterestErrors.InterestNotFound);

        _interests.Remove(userInterest);
        Touch();
        return Result.Success();
    }

    public Result RemoveInterest(string slug)
    {
        var userInterest = _interests.FirstOrDefault(i =>
            i.Tag.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));

        if (userInterest is null)
            return Result.Failure(UserInterestErrors.InterestNotFound);

        _interests.Remove(userInterest);
        Touch();
        return Result.Success();
    }

    public bool HasInterest(Guid tagId) =>
        _interests.Any(i => i.TagId == tagId);

    public bool HasInterest(string slug) =>
        _interests.Any(i => i.Tag.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));

    // ================================================================
    // === STATUS MANAGEMENT ===
    // ================================================================

    public Result UpdateStatus(UserStatus status)
    {
        if (!IsValidStatusTransition(Status, status))
            return Result.Failure(UserErrors.InvalidStatusTransition);

        Status = status;

        if (status == UserStatus.Active)
            LastActive = DateTime.UtcNow;

        Touch();
        return Result.Success();
    }

    public Result Delete() => UpdateStatus(UserStatus.Deleted);

    public void MarkAsActive() => LastActive = DateTime.UtcNow;

    private static bool IsValidStatusTransition(UserStatus from, UserStatus to) =>
        (from, to) switch
        {
            (UserStatus.Active, UserStatus.Inactive) => true,
            (UserStatus.Active, UserStatus.Suspended) => true,
            (UserStatus.Inactive, UserStatus.Active) => true,
            (UserStatus.Suspended, UserStatus.Active) => true,
            (_, UserStatus.Deleted) => true,
            _ => false
        };

    // ================================================================
    // === AGE ===
    // ================================================================

    public int? GetAge() =>
        DateOfBirth is null ? null : CalculateAge(DateOfBirth.Value);

    public bool IsAdult() => GetAge() is >= 18;

    private static int CalculateAge(DateTime dateOfBirth)
    {
        var today = DateTime.Today;
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth.Date > today.AddYears(-age))
            age--;
        return age;
    }

    private static bool IsValidAge(DateTime dateOfBirth) =>
        CalculateAge(dateOfBirth) >= 18;

    // ================================================================
    // === BUSINESS RULES ===
    // ================================================================

    public bool CanContact(User otherUser)
    {
        return Status == UserStatus.Active
            && otherUser.Status == UserStatus.Active
            && !HasRole("Blocked")
            && !otherUser.HasRole("Blocked");
    }

    // ================================================================
    // === PRIVATE HELPERS ===
    // ================================================================

    private void RecalculateProfileCompleteness()
    {
        ProfileCompleted = DateOfBirth.HasValue && Gender.HasValue;
    }

    private void Touch() => UpdatedAt = DateTime.UtcNow;
}

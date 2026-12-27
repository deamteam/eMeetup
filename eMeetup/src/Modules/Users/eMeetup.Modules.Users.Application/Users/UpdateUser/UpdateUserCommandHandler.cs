using System.Data;
using System.Net;
using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Application.Abstractions.Data;
using eMeetup.Modules.Users.Application.Abstractions.Identity;
using eMeetup.Modules.Users.Domain.Interfaces.Repositories;
using eMeetup.Modules.Users.Domain.Interfaces.Services;
using eMeetup.Modules.Users.Domain.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Users.Application.Users.UpdateUser;

internal sealed class UpdateUserCommandHandler(
    IUserRepository userRepository,
    IUserInterestRepository userInterestRepository,
    IUnitOfWork unitOfWork,
    ILogger<UpdateUserCommandHandler> logger)
    : ICommandHandler<UpdateUserCommand>
{
    public async Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        using var loggerScope = logger.BeginScope("UserUpdate {IdentityId}", request.IdentityId);

        try
        {
            logger.LogInformation("Starting user update for {IdentityId}", request.IdentityId);

            // 1. Get user
            var user = await userRepository.GetByIdentityIdAsync(request.IdentityId, cancellationToken);
            if (user == null)
                return Result.Failure(UserErrors.NotFoundByIdentity(request.IdentityId));

            var updates = new UserUpdateSet(user);

            // 2. Handle bio
            if (request.Bio != user.Bio)
            {
                user.UpdateBio(request.Bio);
                updates.Bio = request.Bio;
                logger.LogInformation("Updated bio for user {UserId}", user.Id);
            }

            // 3. Handle location
            if (request.Locality != user.Locality)
            {
                user.UpdateLocality(request.Locality);
                updates.Locality = request.Locality;
            }

            if (request.Street != user.Street)
            {
                user.UpdateStreet(request.Street);
                updates.Street = request.Street;
            }

            // 4. Handle interests
            var interestsResult = await HandleInterestsAsync(user, request, updates, cancellationToken);
            if (interestsResult.IsFailure)
                return interestsResult;

            // 5. Save changes
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("User update completed for {IdentityId}", request.IdentityId);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "User update failed for {IdentityId}", request.IdentityId);
            return Result.Failure(UserErrors.UpdateFailed);
        }
    }

    private async Task<Result> HandleInterestsAsync(
        User user,
        UpdateUserCommand request,
        UserUpdateSet updates,
        CancellationToken cancellationToken)
    {
        // Get current interests
        var currentInterests = await userInterestRepository.GetByUserIdAsync(user.Id, cancellationToken);
        var currentInterestsSet = new HashSet<string>(
            currentInterests.Select(ui => ui.Tag.Name.Trim()),
            StringComparer.OrdinalIgnoreCase);

        // Parse requested interests
        var requestedInterestsSet = ParseInterestNames(request.Interests);

        // Check if interests changed (order doesn't matter)
        if (!AreInterestSetsEqual(currentInterestsSet, requestedInterestsSet))
        {
            // Update user interests
            var updatedInterests = await userInterestRepository.UpdateUserInterestsAsync(
                user.Id,
                request.Interests ?? string.Empty,
                cancellationToken);

            // Create comma-separated string of tag names for Keycloak
            updates.Interests = updatedInterests.Any()
                ? string.Join(", ", updatedInterests.Select(ui => ui.Tag.Name))
                : null;

            logger.LogInformation("Updated interests for user {UserId}: {Interests}",
                user.Id, updates.Interests ?? "none");
        }

        return Result.Success();
    }

    private static HashSet<string> ParseInterestNames(string? interests)
    {
        if (string.IsNullOrWhiteSpace(interests))
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        return interests.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(i => i.Trim())
            .Where(i => !string.IsNullOrWhiteSpace(i))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private static bool AreInterestSetsEqual(HashSet<string>? set1, HashSet<string>? set2)
    {
        // If both are null or empty
        if ((set1 == null || set1.Count == 0) && (set2 == null || set2.Count == 0))
            return true;

        // If one is null/empty and the other has items
        if (set1 == null || set2 == null)
            return false;

        return set1.Count == set2.Count && set1.SetEquals(set2);
    }

    private sealed class UserUpdateSet
    {
        // Current values
        public string? Bio { get; set; }
        public string? Locality { get; set; }
        public string? Street { get; set; }
        public string? Interests { get; set; }

        // Original values
        public string? OriginalBio { get; }
        public string? OriginalLocality { get; }
        public string? OriginalStreet { get; }
        public string? OriginalInterests { get; }

        public UserUpdateSet(User user)
        {
            // Store original values
            OriginalBio = user.Bio;

            OriginalLocality = user.Locality;
            OriginalStreet = user.Street;

            if (user.Interests != null && user.Interests.Any())
            {
                OriginalInterests = string.Join(", ", user.Interests.Select(i => i.Tag.Name));
            }

            // Initialize current values
            Locality = user.Locality;
            Street = user.Street;
            Bio = user.Bio;
            Interests = OriginalInterests;
        }
    }
}

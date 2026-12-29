using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Domain.Users;
using Microsoft.AspNetCore.Http;

namespace eMeetup.Modules.Users.Domain.Interfaces.Services;

public interface IUserPhotoUpdateService
{
    Task<PhotoUpdateResult> UpdateUserPhotosAsync(
        Guid userId, List<IFormFile>? photos, bool makeFirstPrimary, bool deleteAll,
        CancellationToken cancellationToken = default);

    Task<PhotoUpdateResult> ReplaceUserPhotoAsync(
        ReplaceUserPhotoCommand command, CancellationToken cancellationToken = default);

    Task<Result> SetPrimaryPhotoAsync(
        Guid userId, Guid photoId, CancellationToken cancellationToken = default);

    Task<Result> ReorderPhotosAsync(
        Guid userId, List<Guid> orderedPhotoIds, CancellationToken cancellationToken = default);

    Task<PrimaryPhotoInfo?> GetPrimaryPhotoInfoAsync(
        Guid userId, CancellationToken cancellationToken = default);

    Task<string?> GetPrimaryPhotoUrlAsync(
        Guid userId, CancellationToken cancellationToken = default);

    Task<PhotoSummary> GetPhotoSummaryAsync(
        Guid userId, CancellationToken cancellationToken = default);

    Task<PhotoValidationResult> ValidatePhotosAsync(
        List<IFormFile> photos, CancellationToken cancellationToken = default);

    Task DeleteFilesAfterCommitAsync(
        IReadOnlyCollection<string> urls, CancellationToken cancellationToken = default);
}


// Supporting DTOs and Results
public class UpdateUserPhotosCommand
{
    public Guid UserId { get; set; }
    public List<IFormFile>? Photos { get; set; }
}

public class ReplaceUserPhotoCommand
{
    public Guid UserId { get; set; }
    public IFormFile? NewPhoto { get; set; }
}

public sealed class PhotoUpdateResult
{
    public Guid UserId { get; set; }
    public bool Success { get; set; }
    public List<string> Errors { get; } = new();

    public List<UserPhoto> CreatedPhotos { get; } = new();
    public List<UserPhoto> UpdatedPhotos { get; } = new();
    public List<UserPhoto> DeletedPhotos { get; } = new();

    // URL файлов, загруженных в S3 в текущей операции (удалять при откате до SaveChanges)
    public List<string> UploadedFileUrls { get; } = new();

    // URL файлов, которые нужно удалить из S3 ПОСЛЕ успешного SaveChanges
    public List<string> FilesToDeleteAfterCommit { get; } = new();

    public UserPhoto? NewPrimaryPhoto { get; set; }
    public string? NewPrimaryPhotoUrl { get; set; }
}

public class PhotoValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<IFormFile> ValidFiles { get; set; } = new();
}

public class FileValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class ValidationResult
{
    public bool IsValid => !Errors.Any();
    public List<string> Errors { get; set; } = new();
}

public class PrimaryPhotoInfo
{
    public Guid PhotoId { get; set; }
    public string Url { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public bool IsPrimary { get; set; }
    public DateTime UploadedAt { get; set; }
    public Guid UserId { get; set; }
}

public class PhotoSummary
{
    public Guid UserId { get; set; }
    public int TotalCount { get; set; }
    public bool HasPhotos { get; set; }
    public bool HasPrimaryPhoto { get; set; }
    public string? PrimaryPhotoUrl { get; set; }
    public Guid? PrimaryPhotoId { get; set; }
    public List<PhotoItem> Photos { get; set; } = new();
}

public class PhotoItem
{
    public Guid Id { get; set; }
    public string Url { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public bool IsPrimary { get; set; }
    public DateTime UploadedAt { get; set; }
}

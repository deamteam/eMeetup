using eMeetup.Common.Domain;
using eMeetup.Modules.Users.Domain.Interfaces.Repositories;
using eMeetup.Modules.Users.Domain.Interfaces.Services;
using eMeetup.Modules.Users.Domain.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace eMeetup.Modules.Users.Infrastructure.Services;

public sealed class UserPhotoUpdateService : IUserPhotoUpdateService
{
    private readonly IUserPhotoRepository _photoRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly ILogger<UserPhotoUpdateService> _logger;

    public UserPhotoUpdateService(
        IUserPhotoRepository photoRepository,
        IFileStorageService fileStorageService,
        ILogger<UserPhotoUpdateService> logger)
    {
        _photoRepository = photoRepository;
        _fileStorageService = fileStorageService;
        _logger = logger;
    }

    // ───────────────────────── Основное обновление (подготовка изменений) ─────────────────────────

    public async Task<PhotoUpdateResult> UpdateUserPhotosAsync(
        Guid userId,
        List<IFormFile>? photos,
        bool makeFirstPrimary,
        bool deleteAll, // <-- Явный флаг для удаления
        CancellationToken cancellationToken = default)
    {
        var result = new PhotoUpdateResult { UserId = userId };

        try
        {
            _logger.LogInformation(
                "Preparing photo update for user {UserId}. MakeFirstPrimary: {MakeFirstPrimary}, DeleteAll: {DeleteAll}, NewPhotos: {Count}",
                userId, makeFirstPrimary, deleteAll, photos?.Count ?? 0);

            var existingPhotos = await _photoRepository.GetByUserIdWithTrackingAsync(userId, cancellationToken);

            // 1. ЯВНОЕ УДАЛЕНИЕ ВСЕХ ФОТО
            if (deleteAll)
            {
                _logger.LogInformation("Deleting all photos for user {UserId} (DeleteAll = true)", userId);

                foreach (var photo in existingPhotos)
                {
                    await _photoRepository.DeleteAsync(photo.Id, cancellationToken);
                    result.DeletedPhotos.Add(photo);
                    result.FilesToDeleteAfterCommit.Add(photo.Url);
                }

                result.NewPrimaryPhotoUrl = null;
                result.Success = true;
                return result;
            }

            // 2. НЕТ НОВЫХ ФОТО (No-op)
            // Если photos == null или пустой, и не указан DeleteAll — ничего не меняем.
            if (photos == null || photos.Count == 0)
            {
                _logger.LogInformation("No new photos provided for user {UserId}. Existing photos are left untouched.", userId);

                var currentPrimary = existingPhotos.FirstOrDefault(p => p.IsPrimary);
                result.NewPrimaryPhoto = currentPrimary;
                result.NewPrimaryPhotoUrl = currentPrimary?.Url;
                result.Success = true;
                return result;
            }

            // 3. ОБНОВЛЕНИЕ / ЗАГРУЗКА ФОТО
            await ProcessPhotoUpdatesAsync(
                userId, photos, existingPhotos, makeFirstPrimary, result, cancellationToken);

            // Вычисляем текущее главное фото
            var primary = existingPhotos.Concat(result.CreatedPhotos).FirstOrDefault(p => p.IsPrimary);
            result.NewPrimaryPhoto = primary;
            result.NewPrimaryPhotoUrl = primary?.Url;

            result.Success = result.Errors.Count == 0;
            _logger.LogInformation(
                "Prepared photo update for {UserId}. Created={Created}, Updated={Updated}, Deleted={Deleted}, ToDeleteInS3={ToDelete}",
                userId, result.CreatedPhotos.Count, result.UpdatedPhotos.Count,
                result.DeletedPhotos.Count, result.FilesToDeleteAfterCommit.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to prepare photos for user {UserId}", userId);
            result.Errors.Add($"Failed to prepare photos: {ex.Message}");
            result.Success = false;
        }

        return result;
    }

    // ───────────────────────── Замена одного фото ─────────────────────────

    public async Task<PhotoUpdateResult> ReplaceUserPhotoAsync(
        ReplaceUserPhotoCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = new PhotoUpdateResult { UserId = command.UserId };

        try
        {
            _logger.LogInformation("Preparing replace photo for user {UserId}", command.UserId);

            if (command.NewPhoto == null)
            {
                result.Errors.Add("New photo file is required");
                result.Success = false;
                return result;
            }

            var existingPhotos = await _photoRepository.GetByUserIdWithTrackingAsync(
                command.UserId, cancellationToken);

            var photoList = new List<IFormFile> { command.NewPhoto };

            await ProcessPhotoUpdatesAsync(
                command.UserId, photoList, existingPhotos,
                makeFirstPrimary: false, result, cancellationToken);

            var primary = existingPhotos.Concat(result.CreatedPhotos).FirstOrDefault(p => p.IsPrimary);
            result.NewPrimaryPhoto = primary;
            result.NewPrimaryPhotoUrl = primary?.Url;
            result.Success = result.Errors.Count == 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to prepare replace photo for user {UserId}", command.UserId);
            result.Errors.Add($"Failed to replace photo: {ex.Message}");
            result.Success = false;
        }

        return result;
    }

    // ───────────────────────── SetPrimary / Reorder ─────────────────────────

    public async Task<Result> SetPrimaryPhotoAsync(
        Guid userId, Guid photoId, CancellationToken cancellationToken = default)
    {
        try
        {
            var photos = await _photoRepository.GetByUserIdWithTrackingAsync(userId, cancellationToken);

            var target = photos.FirstOrDefault(p => p.Id == photoId);
            if (target == null)
                return Result.Failure(Error.NotFound("Photos.NotFound", "Photo not found"));

            foreach (var photo in photos)
            {
                if (photo.Id == photoId) photo.SetAsPrimary();
                else if (photo.IsPrimary) photo.SetAsSecondary();

                await _photoRepository.UpdateAsync(photo, cancellationToken);
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to set primary photo for user {UserId}", userId);
            return Result.Failure(Error.Failure("Photos.UpdateFailed", ex.Message));
        }
    }

    public async Task<Result> ReorderPhotosAsync(
        Guid userId, List<Guid> orderedPhotoIds, CancellationToken cancellationToken = default)
    {
        try
        {
            var photos = await _photoRepository.GetByUserIdWithTrackingAsync(userId, cancellationToken);

            if (photos.Count != orderedPhotoIds.Count || photos.Any(p => !orderedPhotoIds.Contains(p.Id)))
                return Result.Failure(Error.Validation("Photos.InvalidOrder", "Invalid photo order provided"));

            for (int i = 0; i < orderedPhotoIds.Count; i++)
            {
                var photo = photos.First(p => p.Id == orderedPhotoIds[i]);
                photo.UpdateDisplayOrder(i);
                await _photoRepository.UpdateAsync(photo, cancellationToken);
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to reorder photos for user {UserId}", userId);
            return Result.Failure(Error.Failure("Photos.ReorderFailed", ex.Message));
        }
    }

    // ───────────────────────── Get / Validate ─────────────────────────

    public async Task<PrimaryPhotoInfo?> GetPrimaryPhotoInfoAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        var primaryPhoto = await _photoRepository.GetPrimaryPhotoAsync(userId, cancellationToken);
        if (primaryPhoto == null)
        {
            var allPhotos = await _photoRepository.GetByUserIdAsync(userId, cancellationToken);
            primaryPhoto = allPhotos.OrderBy(p => p.DisplayOrder).FirstOrDefault();
            if (primaryPhoto == null) return null;
        }

        return new PrimaryPhotoInfo
        {
            PhotoId = primaryPhoto.Id,
            Url = primaryPhoto.Url,
            DisplayOrder = primaryPhoto.DisplayOrder,
            IsPrimary = primaryPhoto.IsPrimary,
            UploadedAt = primaryPhoto.UploadedAt,
            UserId = primaryPhoto.UserId
        };
    }

    public async Task<string?> GetPrimaryPhotoUrlAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        var info = await GetPrimaryPhotoInfoAsync(userId, cancellationToken);
        return info?.Url;
    }

    public async Task<PhotoSummary> GetPhotoSummaryAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        var photos = await _photoRepository.GetByUserIdAsync(userId, cancellationToken);
        var primaryPhoto = await _photoRepository.GetPrimaryPhotoAsync(userId, cancellationToken);
        var hasPhotos = await _photoRepository.HasPhotosAsync(userId, cancellationToken);

        return new PhotoSummary
        {
            UserId = userId,
            TotalCount = photos.Count,
            HasPhotos = hasPhotos,
            HasPrimaryPhoto = primaryPhoto != null,
            PrimaryPhotoUrl = primaryPhoto?.Url,
            PrimaryPhotoId = primaryPhoto?.Id,
            Photos = photos.Select(p => new PhotoItem
            {
                Id = p.Id,
                Url = p.Url,
                DisplayOrder = p.DisplayOrder,
                IsPrimary = p.IsPrimary,
                UploadedAt = p.UploadedAt
            }).ToList()
        };
    }

    public async Task<PhotoValidationResult> ValidatePhotosAsync(
        List<IFormFile> photos, CancellationToken cancellationToken = default)
    {
        var result = new PhotoValidationResult();

        if (photos == null || photos.Count == 0)
        {
            result.IsValid = true;
            return result;
        }

        var duplicateFileNames = photos
            .GroupBy(x => x.FileName)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateFileNames.Any())
            result.Errors.Add($"Duplicate file names found: {string.Join(", ", duplicateFileNames)}");

        foreach (var photo in photos)
        {
            var fileValidation = ValidateFile(photo);
            if (!fileValidation.IsValid)
                result.Errors.AddRange(fileValidation.Errors.Select(e => $"{photo.FileName}: {e}"));
            else
                result.ValidFiles.Add(photo);
        }

        result.IsValid = !result.Errors.Any();
        return result;
    }

    // ───────────────────────── Удаление файлов после коммита ─────────────────────────

    public async Task DeleteFilesAfterCommitAsync(
        IReadOnlyCollection<string> urls, CancellationToken cancellationToken = default)
    {
        if (urls.Count == 0) return;

        _logger.LogInformation("Deleting {Count} files from storage after commit", urls.Count);

        foreach (var url in urls)
        {
            try
            {
                await _fileStorageService.DeleteFileAsync(url, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete file after commit: {Url}", url);
            }
        }
    }

    // ───────────────────────── Приватные методы ─────────────────────────

    private FileValidationResult ValidateFile(IFormFile file)
    {
        var result = new FileValidationResult();

        if (file == null || file.Length == 0)
        {
            result.Errors.Add("File is empty");
            return result;
        }

        const long maxFileSize = 10 * 1024 * 1024;
        if (file.Length > maxFileSize)
            result.Errors.Add($"File size exceeds maximum allowed size of {maxFileSize / 1024 / 1024}MB");

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (string.IsNullOrEmpty(extension) || !allowedExtensions.Contains(extension))
            result.Errors.Add($"File extension '{extension}' is not allowed. Allowed extensions: {string.Join(", ", allowedExtensions)}");

        var allowedMimeTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/bmp", "image/webp" };

        if (!string.IsNullOrEmpty(file.ContentType) &&
            !allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
            result.Errors.Add($"File type '{file.ContentType}' is not allowed");

        result.IsValid = !result.Errors.Any();
        return result;
    }

    private async Task ProcessPhotoUpdatesAsync(
        Guid userId,
        List<IFormFile> newPhotos,
        List<UserPhoto> existingPhotos,
        bool makeFirstPrimary,
        PhotoUpdateResult result,
        CancellationToken cancellationToken)
    {
        var existingByFileName = existingPhotos.ToDictionary(p => GetFileNameFromUrl(p.Url));
        var processedIds = new HashSet<Guid>();

        for (int i = 0; i < newPhotos.Count; i++)
        {
            var formFile = newPhotos[i];
            var fileName = formFile.FileName;
            var isPrimary = makeFirstPrimary && i == 0;
            var displayOrder = i;

            try
            {
                if (existingByFileName.TryGetValue(fileName, out var existingPhoto))
                {
                    UpdateExistingPhoto(existingPhoto, displayOrder, isPrimary, result);
                    processedIds.Add(existingPhoto.Id);
                    existingByFileName.Remove(fileName);
                }
                else
                {
                    await CreateNewPhotoAsync(userId, formFile, displayOrder, isPrimary, result, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process photo {FileName} for user {UserId}", fileName, userId);
                result.Errors.Add($"Failed to process '{fileName}': {ex.Message}");
            }
        }

        // Всё, чего нет в новом списке — удаляем из трекера и S3 (после коммита)
        foreach (var photo in existingByFileName.Values)
        {
            await _photoRepository.DeleteAsync(photo.Id, cancellationToken);
            result.DeletedPhotos.Add(photo);
            result.FilesToDeleteAfterCommit.Add(photo.Url);
        }
    }

    private void UpdateExistingPhoto(
        UserPhoto photo, int newDisplayOrder, bool newIsPrimary, PhotoUpdateResult result)
    {
        var changesMade = false;

        if (photo.DisplayOrder != newDisplayOrder)
        {
            var orderResult = photo.UpdateDisplayOrder(newDisplayOrder);
            if (orderResult.IsSuccess) changesMade = true;
            else result.Errors.Add($"Failed to update display order for {photo.Url}: {orderResult.Error}");
        }

        if (newIsPrimary && !photo.IsPrimary)
        {
            photo.SetAsPrimary();
            changesMade = true;
        }

        if (changesMade)
            result.UpdatedPhotos.Add(photo);
    }

    private async Task CreateNewPhotoAsync(
        Guid userId,
        IFormFile formFile,
        int displayOrder,
        bool isPrimary,
        PhotoUpdateResult result,
        CancellationToken cancellationToken)
    {
        var uploadResult = await _fileStorageService.UploadFileAsync(formFile, cancellationToken);
        if (uploadResult.IsFailure)
        {
            result.Errors.Add($"Failed to upload '{formFile.FileName}': {uploadResult.Error}");
            return;
        }

        result.UploadedFileUrls.Add(uploadResult.Value.Url);

        var photoResult = UserPhoto.Create(userId, uploadResult.Value.Url, displayOrder, isPrimary);
        if (photoResult.IsFailure)
        {
            result.Errors.Add($"Failed to create photo for '{formFile.FileName}': {photoResult.Error}");
            return;
        }

        try
        {
            await _photoRepository.AddAsync(photoResult.Value, cancellationToken);
            result.CreatedPhotos.Add(photoResult.Value);
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Failed to track photo '{formFile.FileName}': {ex.Message}");
            throw;
        }
    }

    private static string GetFileNameFromUrl(string url)
    {
        try
        {
            var uri = new Uri(url, UriKind.RelativeOrAbsolute);
            return Path.GetFileName(uri.LocalPath);
        }
        catch
        {
            var lastSlash = url.LastIndexOf('/');
            return lastSlash >= 0 && lastSlash < url.Length - 1
                ? url.Substring(lastSlash + 1)
                : url;
        }
    }
}


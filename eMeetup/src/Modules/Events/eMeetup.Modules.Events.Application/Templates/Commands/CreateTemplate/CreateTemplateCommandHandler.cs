using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Abstractions.Data;
using eMeetup.Modules.Events.Domain.ActivityCategories;
using eMeetup.Modules.Events.Domain.Templates;

namespace eMeetup.Modules.Events.Application.Templates.Commands.CreateTemplate;

internal sealed class CreateTemplateCommandHandler(
    IActivityTemplateRepository templateRepository,
    IActivityCategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateTemplateCommand, Guid>
{
    public async Task<Result<Guid>> Handle(
        CreateTemplateCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Проверяем категорию
        var categoryExists = await categoryRepository.ExistsAsync(
            request.CategoryId, cancellationToken);

        if (!categoryExists)
            return Result.Failure<Guid>(
                ActivityTemplateErrors.CategoryNotFound(request.CategoryId));

        // 2. Создаём шаблон
        var templateResult = ActivityTemplate.Create(
            organizerId: request.OrganizerId,
            title: request.Title,
            description: request.Description ?? string.Empty,
            categoryId: request.CategoryId,
            location: request.Location,
            maxParticipants: request.MaxParticipants,
            minParticipants: request.MinParticipants,
            icon: request.Icon,
            color: request.Color,
            sourceActivityId: null);

        if (templateResult.IsFailure)
            return Result.Failure<Guid>(templateResult.Error);

        // 3. Сохраняем
        await templateRepository.AddAsync(templateResult.Value, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(templateResult.Value.Id);
    }
}

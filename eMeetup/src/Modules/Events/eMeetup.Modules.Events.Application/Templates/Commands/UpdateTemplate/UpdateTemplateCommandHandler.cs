using eMeetup.Common.Application.Messaging;
using eMeetup.Common.Domain;
using eMeetup.Modules.Events.Application.Abstractions.Authentication;
using eMeetup.Modules.Events.Application.Abstractions.Data;
using eMeetup.Modules.Events.Domain.ActivityCategories;
using eMeetup.Modules.Events.Domain.Templates;

namespace eMeetup.Modules.Events.Application.Templates.Commands.UpdateTemplate;

internal sealed class UpdateTemplateCommandHandler(
    IActivityTemplateRepository templateRepository,
    IActivityCategoryRepository categoryRepository,
    IOrganizerContext organizerContext,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateTemplateCommand>
{
    public async Task<Result> Handle(
        UpdateTemplateCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Находим шаблон
        var template = await templateRepository.GetByIdAsync(
            request.TemplateId, cancellationToken);

        if (template is null)
            return Result.Failure(
                ActivityTemplateErrors.NotFound(request.TemplateId));

        // 2. Проверяем права
        if (template.OrganizerId != organizerContext.OrganizerId)
            return Result.Failure(ActivityTemplateErrors.NotOwner);

        // 3. Проверяем категорию
        var categoryExists = await categoryRepository.ExistsAsync(
            request.CategoryId, cancellationToken);

        if (!categoryExists)
            return Result.Failure(
                ActivityTemplateErrors.CategoryNotFound(request.CategoryId));

        // 4. Обновляем через домен
        var updateResult = template.Update(
            title: request.Title,
            description: request.Description ?? string.Empty,
            categoryId: request.CategoryId,
            location: request.Location,
            maxParticipants: request.MaxParticipants,
            minParticipants: request.MinParticipants,
            icon: request.Icon,
            color: request.Color);

        if (updateResult.IsFailure)
            return updateResult;

        // 5. Сохраняем
        templateRepository.Update(template);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

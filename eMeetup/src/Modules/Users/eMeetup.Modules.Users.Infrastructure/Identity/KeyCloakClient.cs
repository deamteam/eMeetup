using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading;
using eMeetup.Modules.Users.Domain.Users;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace eMeetup.Modules.Users.Infrastructure.Identity;

internal sealed class KeyCloakClient(HttpClient httpClient)
{
    // ───────────────────────── Регистрация ─────────────────────────

    // POST /admin/realms/{realm}/users
    internal async Task<Guid> RegisterUserAsync(
        UserRepresentation user,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "users",
            user,
            cancellationToken);

        await EnsureSuccessAsync(response, "RegisterUser", cancellationToken);

        return ExtractIdentityIdFromLocationHeader(response);
    }

    // ───────────────────────── Чтение ─────────────────────────

    // GET /admin/realms/{realm}/users/{id}
    internal async Task<UserProfileRepresentation> GetUserAsync(
        Guid identityId,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            $"users/{identityId}",
            cancellationToken);

        await EnsureSuccessAsync(response, $"GetUser({identityId})", cancellationToken);

        return await response.Content.ReadFromJsonAsync<UserProfileRepresentation>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("Failed to deserialize user response");
    }

    // GET /admin/realms/{realm}/users?email=...
    internal async Task<UserProfileRepresentation?> GetUserByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            $"users?email={Uri.EscapeDataString(email)}",
            cancellationToken);

        await EnsureSuccessAsync(response, $"GetUserByEmail({email})", cancellationToken);

        var users = await response.Content.ReadFromJsonAsync<List<UserProfileRepresentation>>(
            cancellationToken: cancellationToken);

        return users?.FirstOrDefault();
    }

    // ───────────────────────── Обновление ─────────────────────────

    // PUT /admin/realms/{realm}/users/{id}
    internal async Task UpdateUserAsync(
        Guid identityId,
        UserProfileRepresentation user,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            $"users/{identityId}",
            user,
            cancellationToken);

        await EnsureSuccessAsync(response, $"UpdateUser({identityId})", cancellationToken);
    }

    // ───────────────────────── Сброс пароля ─────────────────────────

    // PUT /admin/realms/{realm}/users/{id}/reset-password
    internal async Task ResetPasswordAsync(
        Guid identityId,
        CredentialRepresentation credential,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            $"users/{identityId}/reset-password",
            credential,
            cancellationToken);

        await EnsureSuccessAsync(response, $"ResetPassword({identityId})", cancellationToken);
    }

    // ───────────────────────── Удаление ─────────────────────────

    // DELETE /admin/realms/{realm}/users/{id}
    internal async Task DeleteUserAsync(
        Guid identityId,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync(
            $"users/{identityId}",
            cancellationToken);

        // 404 при удалении — идемпотентно, считаем успехом (пользователя уже нет)
        if (response.StatusCode == HttpStatusCode.NotFound)
            return;

        await EnsureSuccessAsync(response, $"DeleteUser({identityId})", cancellationToken);
    }

    // ───────────────────────── Helpers ─────────────────────────

    private static Guid ExtractIdentityIdFromLocationHeader(HttpResponseMessage response)
    {
        const string usersSegmentName = "users/";

        var locationHeader = response.Headers.Location?.PathAndQuery;
        if (locationHeader is null)
            throw new InvalidOperationException("Location header is null");

        var userSegmentValueIndex = locationHeader.IndexOf(
            usersSegmentName,
            StringComparison.InvariantCultureIgnoreCase);

        if (userSegmentValueIndex < 0)
            throw new InvalidOperationException(
                $"Location header doesn't contain '{usersSegmentName}': {locationHeader}");

        var identityIdString = locationHeader
            .Substring(userSegmentValueIndex + usersSegmentName.Length)
            .Trim('/');

        if (!Guid.TryParse(identityIdString, out var identityId))
            throw new InvalidOperationException(
                $"Keycloak returned non-GUID sub: {identityIdString}");

        return identityId;
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        string operation,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var statusCode = response.StatusCode;

        string errorMessage = "Unknown error";
        try
        {
            var errorObject = JsonSerializer.Deserialize<JsonElement>(errorContent);
            if (errorObject.TryGetProperty("errorMessage", out var errorMessageProp))
                errorMessage = errorMessageProp.GetString() ?? errorMessage;
        }
        catch
        {
            errorMessage = string.IsNullOrWhiteSpace(errorContent) ? errorMessage : errorContent;
        }

        // Пробрасываем как HttpRequestException с StatusCode — сервис уже умеет это ловить
        throw new HttpRequestException(
            $"Keycloak {operation} failed. Status: {statusCode}. Error: {errorMessage}",
            inner: null,
            statusCode: statusCode);
    }
}


public class KeycloakApiException : Exception
{
    public HttpStatusCode? StatusCode { get; set; }
    public required string ResponseContent { get; set; }
    public required Uri RequestUri { get; set; }

    public KeycloakApiException(string message) : base(message) { }
}

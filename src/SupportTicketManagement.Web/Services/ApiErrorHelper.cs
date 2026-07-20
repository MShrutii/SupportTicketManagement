namespace SupportTicketManagement.Web.Services;

public static class ApiErrorHelper
{
    public static UiErrorState FromException(Exception exception, string? title = null)
    {
        if (exception is HttpRequestException)
        {
            return new UiErrorState(
                Title: title ?? "Unable to reach the API",
                Message: "Cannot connect to the API. Start the API project and confirm it is listening on http://localhost:5158.",
                ShowApiHint: true);
        }

        if (exception is ApiException apiException)
        {
            return new UiErrorState(
                Title: title,
                Message: apiException.Message,
                ValidationErrors: FlattenValidationErrors(apiException.ValidationErrors),
                AlertType: apiException.StatusCode == 404 ? "warning" : "danger");
        }

        return new UiErrorState(
            Title: title ?? "Unexpected error",
            Message: exception.Message);
    }

    public static IReadOnlyList<string> FlattenValidationErrors(Dictionary<string, string[]>? errors) =>
        errors?
            .SelectMany(pair => pair.Value.Select(message => $"{pair.Key}: {message}"))
            .ToList() ?? [];
}

public record UiErrorState(
    string? Title = null,
    string? Message = null,
    IReadOnlyList<string>? ValidationErrors = null,
    bool ShowApiHint = false,
    string AlertType = "danger");

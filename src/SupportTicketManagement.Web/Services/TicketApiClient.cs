using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SupportTicketManagement.Web.Models;

namespace SupportTicketManagement.Web.Services;

public class ApiException(string message, int statusCode, Dictionary<string, string[]>? validationErrors = null)
    : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public Dictionary<string, string[]>? ValidationErrors { get; } = validationErrors;
}

public class TicketApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IReadOnlyList<UserResponse>> GetUsersAsync()
    {
        var response = await httpClient.GetAsync("api/users");

        if (!response.IsSuccessStatusCode)
        {
            throw await CreateApiExceptionAsync(response, "Failed to load users.");
        }

        var users = await response.Content.ReadFromJsonAsync<List<UserResponse>>(JsonOptions);
        return users ?? [];
    }

    public async Task<IReadOnlyList<TicketListItemResponse>> GetTicketsAsync(TicketListFilters? filters = null)
    {
        var queryParams = new List<string>();

        if (!string.IsNullOrWhiteSpace(filters?.Search))
        {
            queryParams.Add($"search={Uri.EscapeDataString(filters.Search)}");
        }

        if (filters?.Statuses is { Count: > 0 })
        {
            foreach (var status in filters.Statuses)
            {
                queryParams.Add($"statuses={(int)status}");
            }
        }

        if (filters?.Priorities is { Count: > 0 })
        {
            foreach (var priority in filters.Priorities)
            {
                queryParams.Add($"priorities={(int)priority}");
            }
        }

        if (filters?.AssignedToIds is { Count: > 0 })
        {
            foreach (var assigneeId in filters.AssignedToIds)
            {
                queryParams.Add($"assignedToIds={assigneeId}");
            }
        }

        if (filters?.CreatedByIds is { Count: > 0 })
        {
            foreach (var createdById in filters.CreatedByIds)
            {
                queryParams.Add($"createdByIds={createdById}");
            }
        }

        var url = queryParams.Count == 0
            ? "api/tickets"
            : $"api/tickets?{string.Join('&', queryParams)}";

        var response = await httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            throw await CreateApiExceptionAsync(response, "Failed to load tickets.");
        }

        var tickets = await response.Content.ReadFromJsonAsync<List<TicketListItemResponse>>(JsonOptions);
        return tickets ?? [];
    }

    public async Task<TicketDetailResponse?> GetTicketByIdAsync(int id)
    {
        var response = await httpClient.GetAsync($"api/tickets/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new ApiException(
                $"Failed to load ticket #{id}.",
                (int)response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<TicketDetailResponse>(JsonOptions);
    }

    public async Task<TicketDetailResponse> UpdateTicketAsync(int id, UpdateTicketRequest request)
    {
        var response = await httpClient.PutAsJsonAsync($"api/tickets/{id}", request);

        if (response.IsSuccessStatusCode)
        {
            var ticket = await response.Content.ReadFromJsonAsync<TicketDetailResponse>(JsonOptions);
            return ticket ?? throw new ApiException("Empty response from server.", (int)response.StatusCode);
        }

        throw await CreateApiExceptionAsync(response, "Failed to update ticket.");
    }

    public async Task<TicketDetailResponse> ChangeTicketStatusAsync(int id, ChangeTicketStatusRequest request)
    {
        var response = await httpClient.PatchAsJsonAsync($"api/tickets/{id}/status", request);

        if (response.IsSuccessStatusCode)
        {
            var ticket = await response.Content.ReadFromJsonAsync<TicketDetailResponse>(JsonOptions);
            return ticket ?? throw new ApiException("Empty response from server.", (int)response.StatusCode);
        }

        throw await CreateApiExceptionAsync(response, "Failed to change ticket status.");
    }

    public async Task<TicketDetailResponse> AddCommentAsync(int ticketId, CreateCommentRequest request)
    {
        var response = await httpClient.PostAsJsonAsync($"api/tickets/{ticketId}/comments", request);

        if (response.IsSuccessStatusCode)
        {
            var ticket = await response.Content.ReadFromJsonAsync<TicketDetailResponse>(JsonOptions);
            return ticket ?? throw new ApiException("Empty response from server.", (int)response.StatusCode);
        }

        throw await CreateApiExceptionAsync(response, "Failed to add comment.");
    }

    public async Task<TicketResponse> CreateTicketAsync(CreateTicketRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/tickets", request);

        if (response.IsSuccessStatusCode)
        {
            var ticket = await response.Content.ReadFromJsonAsync<TicketResponse>(JsonOptions);
            return ticket ?? throw new ApiException("Empty response from server.", (int)response.StatusCode);
        }

        throw await CreateApiExceptionAsync(response, "Failed to create ticket.");
    }

    private static async Task<ApiException> CreateApiExceptionAsync(HttpResponseMessage response, string defaultMessage)
    {
        var body = await response.Content.ReadAsStringAsync();
        ApiErrorResponse? error = null;

        try
        {
            error = JsonSerializer.Deserialize<ApiErrorResponse>(body, JsonOptions);
        }
        catch (JsonException)
        {
            // Fall through with generic error message.
        }

        return new ApiException(
            error?.Detail ?? error?.Title ?? defaultMessage,
            (int)response.StatusCode,
            error?.Errors);
    }
}

using System.Net.Http.Json;
using System.Text.Json;
using ConferenceManager.Front.Models;

namespace ConferenceManager.Front.Services;

/// <summary>Ошибка API-службы с текстом, полученным от сервера.</summary>
public class ApiException : Exception
{
    public ApiException(string message) : base(message) { }
}

/// <summary>HTTP-клиент API-службы: инкапсулирует адреса эндпоинтов и обработку ошибок.</summary>
public class ConferenceApiClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public ConferenceApiClient(HttpClient http) => _http = http;

    // ------------------------------------------------------------ конференции
    public async Task<List<ConferenceListItem>> SearchAsync(string? query = null, int? year = null,
        string? status = null, string? city = null)
    {
        var url = "api/conferences?";
        if (!string.IsNullOrWhiteSpace(query)) url += $"q={Uri.EscapeDataString(query)}&";
        if (year.HasValue) url += $"year={year}&";
        if (!string.IsNullOrWhiteSpace(status)) url += $"status={status}&";
        if (!string.IsNullOrWhiteSpace(city)) url += $"city={Uri.EscapeDataString(city)}&";

        return await GetAsync<List<ConferenceListItem>>(url);
    }

    public Task<ConferenceDetails> GetConferenceAsync(Guid id)
        => GetAsync<ConferenceDetails>($"api/conferences/{id}");

    public async Task<ConferenceDetails> CreateConferenceAsync(ConferenceForm form)
        => await SendAsync<ConferenceDetails>(HttpMethod.Post, "api/conferences", form);

    public async Task<ConferenceDetails> UpdateConferenceAsync(Guid id, ConferenceForm form)
        => await SendAsync<ConferenceDetails>(HttpMethod.Put, $"api/conferences/{id}", form);

    public async Task DeleteConferenceAsync(Guid id)
        => await SendAsync<object?>(HttpMethod.Delete, $"api/conferences/{id}", null);

    public async Task<ConferenceDetails> ChangeStatusAsync(Guid id, string status)
        => await SendAsync<ConferenceDetails>(HttpMethod.Post, $"api/conferences/{id}/status",
            new { status });

    // ------------------------------------------------------------ площадки
    public Task<List<VenueDto>> GetVenuesAsync() => GetAsync<List<VenueDto>>("api/venues");

    public async Task<VenueDto> CreateVenueAsync(VenueForm form)
        => await SendAsync<VenueDto>(HttpMethod.Post, "api/venues", form);

    public async Task<VenueDto> UpdateVenueAsync(Guid id, VenueForm form)
        => await SendAsync<VenueDto>(HttpMethod.Put, $"api/venues/{id}", form);

    public async Task DeleteVenueAsync(Guid id)
        => await SendAsync<object?>(HttpMethod.Delete, $"api/venues/{id}", null);

    // ------------------------------------------------------------ комитеты
    public async Task<CommitteeDto> CreateCommitteeAsync(CommitteeForm form)
        => await SendAsync<CommitteeDto>(HttpMethod.Post, "api/committees", form);

    public async Task<CommitteeDto> UpdateCommitteeAsync(Guid id, CommitteeForm form)
        => await SendAsync<CommitteeDto>(HttpMethod.Put, $"api/committees/{id}", form);

    public async Task DeleteCommitteeAsync(Guid id)
        => await SendAsync<object?>(HttpMethod.Delete, $"api/committees/{id}", null);

    // ------------------------------------------------------------ состав комитетов
    public async Task<MemberDto> CreateMemberAsync(MemberForm form)
        => await SendAsync<MemberDto>(HttpMethod.Post, "api/members", form);

    public async Task<MemberDto> UpdateMemberAsync(Guid id, MemberForm form)
        => await SendAsync<MemberDto>(HttpMethod.Put, $"api/members/{id}", form);

    public async Task DeleteMemberAsync(Guid id)
        => await SendAsync<object?>(HttpMethod.Delete, $"api/members/{id}", null);

    // ------------------------------------------------------------ ключевые даты
    public async Task<MilestoneDto> CreateMilestoneAsync(MilestoneForm form)
        => await SendAsync<MilestoneDto>(HttpMethod.Post, "api/milestones", form);

    public async Task<MilestoneDto> UpdateMilestoneAsync(Guid id, MilestoneForm form)
        => await SendAsync<MilestoneDto>(HttpMethod.Put, $"api/milestones/{id}", form);

    public async Task DeleteMilestoneAsync(Guid id)
        => await SendAsync<object?>(HttpMethod.Delete, $"api/milestones/{id}", null);

    // ------------------------------------------------------------ низкоуровневые операции
    private async Task<T> GetAsync<T>(string url)
    {
        var response = await _http.GetAsync(url);
        return await ReadAsync<T>(response);
    }

    private async Task<T> SendAsync<T>(HttpMethod method, string url, object? body)
    {
        using var request = new HttpRequestMessage(method, url);
        if (body is not null)
            request.Content = JsonContent.Create(body, options: JsonOptions);

        var response = await _http.SendAsync(request);
        return await ReadAsync<T>(response);
    }

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        var payload = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            var message = payload;
            try
            {
                using var document = JsonDocument.Parse(payload);
                if (document.RootElement.TryGetProperty("error", out var error))
                    message = error.GetString() ?? payload;
                else if (document.RootElement.TryGetProperty("title", out var title))
                    message = title.GetString() ?? payload;
            }
            catch (JsonException)
            {
                // тело ответа не JSON — используем как есть
            }

            throw new ApiException(string.IsNullOrWhiteSpace(message)
                ? $"Ошибка запроса: {(int)response.StatusCode}"
                : message);
        }

        if (typeof(T) == typeof(object) || string.IsNullOrWhiteSpace(payload))
            return default!;

        return JsonSerializer.Deserialize<T>(payload, JsonOptions)!;
    }
}

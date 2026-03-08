using System.Net.Http.Json;
using Common.Models;
using Microsoft.AspNetCore.WebUtilities;
using UI.Application.Interfaces;
using UI.Domain.Models;

namespace UI.Application.ApiClients;

public class CredentialGroupApiClient(HttpClient http) : ICredentialGroupApiClient
{
    public async Task<List<CredentialGroupViewModel>?> GetAllAsync(bool includeCredentials = true,
        CancellationToken cancellationToken = default)
    {
        var uri = QueryHelpers.AddQueryString(BuildUri(),
            new Dictionary<string, string?>
            {
                ["includeCredentials"] = includeCredentials.ToString()
            });

        var response = await http.GetAsync(uri, cancellationToken);

        if (!response.IsSuccessStatusCode)
            return null;

        var groups = await response.Content.ReadFromJsonAsync<List<CredentialGroupDto>>(cancellationToken);

        return groups?.Select(g => new CredentialGroupViewModel(g)).ToList() ?? [];
    }

    public async Task<CredentialGroupViewModel?> CreateAsync(CredentialGroupViewModel model, 
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(BuildUri(), model.ToDto(), cancellationToken);

        if (!response.IsSuccessStatusCode)
            return null;

        var dto = await response.Content
            .ReadFromJsonAsync<CredentialGroupDto>(cancellationToken);

        return dto is null ? null : new CredentialGroupViewModel(dto);
    }

    public async Task<bool> UpdateAsync(CredentialGroupViewModel model, CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync(BuildUri(model.Id.ToString()), model.ToDto(), cancellationToken);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.DeleteAsync(BuildUri(id.ToString()), cancellationToken);

        return response.IsSuccessStatusCode;
    }

    public async Task<CredentialGroupViewModel?> GetByIdAsync(Guid id, bool includeCredentials = true, 
        CancellationToken cancellationToken = default)
    {
        var uri = QueryHelpers.AddQueryString(BuildUri(id.ToString()),
            new Dictionary<string, string?>
            {
                ["includeCredentials"] = includeCredentials.ToString()
            });
        
        var response = await http.GetAsync(uri, cancellationToken);

        if (!response.IsSuccessStatusCode)
            return null;

        var dto = await response.Content
            .ReadFromJsonAsync<CredentialGroupDto>(cancellationToken);

        return dto is null ? null : new CredentialGroupViewModel(dto);
    }

    private static string BuildUri(string request = "") =>
        string.IsNullOrEmpty(request) ? $"/api/credentials/groups" : $"/api/credentials/groups/{request}";
}
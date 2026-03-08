using System.Net.Http.Json;
using Common.Models;
using UI.Application.Interfaces;
using UI.Domain.Models;

namespace UI.Application.ApiClients;

public class CredentialApiClient(HttpClient http) : ICredentialApiClient
{
    public async Task<List<CredentialViewModel>?> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync(BuildUri(), cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;
        
        var credentials = await response.Content.ReadFromJsonAsync<List<CredentialDto>>(cancellationToken: cancellationToken);
        return credentials is null 
            ? [] 
            : credentials.Select(c => new CredentialViewModel(c)).ToList();
    }

    public async Task<CredentialViewModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync(BuildUri(id.ToString()), cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;
        
        var credential = await response.Content.ReadFromJsonAsync<CredentialDto>(cancellationToken: cancellationToken);

        return credential is null
            ? null
            : new CredentialViewModel(credential);
    }

    public async Task<CredentialViewModel?> CreateAsync(CredentialViewModel model, CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(BuildUri(), model.ToDto(), cancellationToken);

        if (!response.IsSuccessStatusCode)
            return null;

        var credential = await response.Content.ReadFromJsonAsync<CredentialDto>(cancellationToken: cancellationToken);
        
        return credential is not null ? new CredentialViewModel(credential) : null;
    }

    public async Task<bool> UpdateAsync(CredentialViewModel model, CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync(BuildUri(model.Id.ToString()), model.ToDto(), cancellationToken);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(Guid credentialId, CancellationToken cancellationToken = default)
    {
        var response = await http.DeleteAsync(BuildUri(credentialId.ToString()), cancellationToken);

        return response.IsSuccessStatusCode;
    }

    private static string BuildUri(string request = "") =>
        string.IsNullOrEmpty(request) ? $"/api/credentials" : $"/api/credentials/{request}";
}
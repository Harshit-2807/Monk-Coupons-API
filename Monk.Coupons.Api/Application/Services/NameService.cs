using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Infrastructure.Repositories;

namespace Monk.Coupons.Api.Application.Services;

public sealed class NameService(NameRepository nameRepository, IHttpClientFactory httpClientFactory) : INameService
{
    private const string BaseUrl = "https://api.agify.io";

    public async Task<string> GetNameInfoAsync(string name)
    {
        if (nameRepository.IsPresent(name, out var cachedResponse))
        {
            return cachedResponse!;
        }

        var client = httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(BaseUrl);
        
        var response = await client.GetAsync($"?name={name}");
        response.EnsureSuccessStatusCode();
        
        var responseString = await response.Content.ReadAsStringAsync();
        
        var nameRecord = new NameRecord
        {
            Name = name,
            Response = responseString
        };
        
        await nameRepository.AddName(nameRecord);
        
        return responseString;
    }
}
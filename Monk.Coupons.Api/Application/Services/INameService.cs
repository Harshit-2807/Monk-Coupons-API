namespace Monk.Coupons.Api.Application.Services;

public interface INameService
{
    Task<string> GetNameInfoAsync(string name);
}
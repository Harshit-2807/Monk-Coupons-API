using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Infrastructure.Persistence;

namespace Monk.Coupons.Api.Infrastructure.Repositories;

public sealed class NameRepository(CouponsDbContext dbContext)
{
    public bool IsPresent(string name, out string? result)
    {
        result = dbContext.Names.FirstOrDefault(record => record.Name == name)?.Response;
        return !string.IsNullOrEmpty(result);
    }

    public async Task AddName(NameRecord nameRecord)
    {
        dbContext.Names.Add(nameRecord);
        await dbContext.SaveChangesAsync();
    }
}
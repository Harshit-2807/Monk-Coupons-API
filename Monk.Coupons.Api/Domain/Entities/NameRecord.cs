using System.ComponentModel.DataAnnotations;

namespace Monk.Coupons.Api.Domain.Entities;

public class NameRecord
{
    [Key]
    public string Name { get; init; }
    public string Response { get; init; }
}
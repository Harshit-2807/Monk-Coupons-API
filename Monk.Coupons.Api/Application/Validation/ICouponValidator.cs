using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Validation;

public interface ICouponValidator
{
    CouponType SupportedType { get; }
    void Validate(string detailsJson);
}
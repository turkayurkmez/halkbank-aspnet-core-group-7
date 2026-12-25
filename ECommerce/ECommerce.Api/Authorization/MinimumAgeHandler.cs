using System;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;

namespace ECommerce.Api.Authorization;

public record MiniumumAgeRequirement(int MinimumAge) : IAuthorizationRequirement ;
public class MinimumAgeHandler : AuthorizationHandler<MiniumumAgeRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MiniumumAgeRequirement requirement)
    {
        //amaç token'dan gelen birthdate değerine göre yaşı hesapla ve uygunsa onayla.
        var claim = context.User.FindFirst("birthdate")?.Value;

        if (DateOnly.TryParseExact(claim,"yyyy-MM-dd",CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthDate))
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            if (calculateAge(birthDate,today) >= requirement.MinimumAge)
            {
                context.Succeed(requirement);
            }
        }


        return Task.CompletedTask;
    }

    private int calculateAge(DateOnly birthDate, DateOnly today)
    {
        var age = today.Year - birthDate.Year;
        if (birthDate.AddYears(age) > today)
        {
            age--;
        }

        return age;
    }
}

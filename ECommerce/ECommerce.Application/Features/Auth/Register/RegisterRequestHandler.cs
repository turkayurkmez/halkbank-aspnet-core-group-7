using System;
using ECommerce.Application.Auth;
using ECommerce.Application.Features.Auth.Login;
using MediatR;

namespace ECommerce.Application.Features.Auth.Register;

public class RegisterRequestHandler(InMemoryUserService userService, IJwtService jwtService) : IRequestHandler<RegisterRequest, AuthResponse>
{
    public Task<AuthResponse> Handle(RegisterRequest request, CancellationToken cancellationToken)
    {
        var user = userService.AddUser(request.Email,request.Password,request.FullName, request.BirthDate, AppRoles.Customer);

        var response = jwtService.CreateToken(user) ;

        return Task.FromResult(response);

    }
}

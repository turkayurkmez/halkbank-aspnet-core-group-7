using System;
using ECommerce.Application.Auth;
using MediatR;

namespace ECommerce.Application.Features.Auth.Login;

public class LoginRequestHandler(InMemoryUserService userService, IJwtService jwtService) : IRequestHandler<LoginRequest, AuthResponse>
{
    public Task<AuthResponse> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = userService.ValidateUser(request.Email, request.Password);
        if (user is null)
        {
            throw new ArgumentException("Kullanıcı adı veya şifre hatalı");
        }

        var response = jwtService.CreateToken(user);
        return Task.FromResult(response); 



    }
}

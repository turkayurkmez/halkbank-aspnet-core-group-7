using System;
using MediatR;

namespace ECommerce.Application.Features.Auth.Login;

public record LoginRequest(string Email, string Password) : IRequest<AuthResponse> ;

public record AuthResponse(string Token, DateTime Expires);


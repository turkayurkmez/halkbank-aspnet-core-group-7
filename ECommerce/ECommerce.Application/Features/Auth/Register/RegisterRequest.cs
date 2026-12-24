using System;
using ECommerce.Application.Features.Auth.Login;
using MediatR;

namespace ECommerce.Application.Features.Auth.Register;

public record RegisterRequest(string Email, string Password, string FullName, DateOnly BirthDate) : IRequest<AuthResponse>;


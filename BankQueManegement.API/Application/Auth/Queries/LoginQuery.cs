using Application.DTOs;
using Application.Interfaces;
using Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Auth.Queries
{
    public class LoginQuery: IRequest<AuthenticationResult>
    {
        public LoginRequestDto Request { get; set; }

        public LoginQuery(LoginRequestDto request)
        {
            Request = request;
        }
    }
    public class LoginQueryHandler : IRequestHandler<LoginQuery, AuthenticationResult>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService _jwtTokenService;
        public LoginQueryHandler(IUserRepository userRepository, IPasswordService passwordService, IJwtTokenService jwtTokenService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<AuthenticationResult> Handle(LoginQuery request, CancellationToken cancellationToken) 
        {
            var user = await _userRepository.GetByEmailAsync(request.Request.Email.ToLowerInvariant());

            if (user == null || !_passwordService.VerifyPassword(request.Request.Password, user.Password))
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            var token = _jwtTokenService.GenerateToken(user);

            return new AuthenticationResult
            {
                UserId = user.Id,
                Email = user.Email,
                Username = user.Username,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            };
        }
    }
}

using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Auth.Commands
{
    public class RegisterCommand : IRequest<AuthenticationResult>
    {
        public RegisterRequestDto Request { get; set; }

        public RegisterCommand(RegisterRequestDto request)
        {
            Request = request;
        }
    }

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthenticationResult>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService _jwtTokenService;
        public RegisterCommandHandler(IUserRepository userRepository, IPasswordService passwordService, IJwtTokenService jwtTokenService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<AuthenticationResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            if (await _userRepository.ExistsAsync(request.Request.Email))
            {
                throw new InvalidOperationException("User with this email already exists.");
            }

            var user = new User
            {
                Username = request.Request.Username,
                Email = request.Request.Email.ToLowerInvariant(),
                Password = _passwordService.HashPassword(request.Request.Password)

            };

            var createdUser = await _userRepository.CreateAsync(user);
            var token = _jwtTokenService.GenerateToken(createdUser);

            return new AuthenticationResult
            {
                UserId = createdUser.Id,
                Email = createdUser.Email,
                Username = createdUser.Username,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            };
        }
    }
   
}

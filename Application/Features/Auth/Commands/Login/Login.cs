using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Common.Exceptions;
using UserManagement.Application.Common.Mappings;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Features.Auth.Commands.Login
{
    public class Login
    {
        public record Command(string Email, string Password) : IRequest<Response>;

        public class Validator : AbstractValidator<Command>
        {
            public Validator()
            {
                RuleFor(r => r.Email).NotEmpty().WithMessage("Your email can't be null")
                    .EmailAddress().WithMessage("Your email is invalid");

                RuleFor(r => r.Password).NotEmpty().WithMessage("Password can't be null")
                    .MinimumLength(8).WithMessage("The length of password must be greater than 8");
            }
        }

        public class Response : IMapFrom<User>
        {
            public int Id { get; set; }
            public string Username { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string AccessToken { get; set; } = null!;
            public int ExpiresIn { get; set; }
        }

        public class Handler : IRequestHandler<Command, Response>
        {
            private readonly IUnitOfWork _unitOfWork;
            private readonly ITokenService _tokenService;
            private readonly IMapper _mapper;

            public Handler(
                IUnitOfWork unitOfWork,
                ITokenService tokenService,
                IMapper mapper)
            {
                _unitOfWork = unitOfWork;
                _tokenService = tokenService;
                _mapper = mapper;
            }

            public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
            {

                var user = await _unitOfWork.Repository<User>().Query()
                    .Include(u => u.Roles)
                    .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

                if (user == null ||
                    !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    throw new BusinessException("Your email or password is incorrect");
                }

                if (!user.IsActive)
                {
                    throw new BusinessException("Your account is banned");
                }

                var token = _tokenService.GenerateAccessToken(user);

                var response = _mapper.Map<Response>(user);
                response.AccessToken = token;
                response.ExpiresIn = 3600;

                return response;
            }
        }

    }
}

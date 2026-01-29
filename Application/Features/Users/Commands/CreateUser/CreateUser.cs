using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Common.Exceptions;
using UserManagement.Application.Common.Mappings;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Features.Users.Commands.CreateUser
{
    public class CreateUser
    {
        public record Command(
             string Username,
             string Email,
             string Password,
             List<int> RoleIds
        ) : IRequest<Response>;
        public class Validator : AbstractValidator<Command>
        {
            public Validator()
            {
                RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(50);
                RuleFor(x => x.Email).NotEmpty().EmailAddress();
                RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
                RuleFor(x => x.RoleIds).NotEmpty();
            }
        }
        public class Response : IMapFrom<User>
        {
            public int Id { get; set; }
            public string Username { get; set; } = null!;
            public string Email { get; set; } = null!;
            public List<int> RoleIds { get; set; } = new List<int>();

            public void Mapping(Profile profile)
            {
                profile.CreateMap<User, Response>()
                    .ForMember(d => d.RoleIds, opt => opt.MapFrom(s => s.Roles.Select(r => r.Id).ToList()));
            }
        }

        public class Handler : IRequestHandler<Command, Response>
        {
            private readonly IUnitOfWork _unitOfWork;
            private readonly IMapper _mapper;

            public Handler(IUnitOfWork unitOfWork, IMapper mapper)
            {
                _unitOfWork = unitOfWork;
                _mapper = mapper;
            }

            public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
            {
                var userRepository = _unitOfWork.Repository<User>();
                var query = userRepository.Query();

                var usernameExist = await query.AnyAsync(
                    u => u.Username == request.Username && !u.IsDeleted);

                if (usernameExist)
                {
                    throw new BusinessException("Username already exists");
                }

                var emailExist = await query.AnyAsync(
                    u => u.Email == request.Email && !u.IsDeleted);

                if (emailExist)
                {
                    throw new BusinessException("Email already exists");
                }

                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                var roles = await _unitOfWork.Repository<Role>().Query()
                    .Where(r => request.RoleIds.Contains(r.Id))
                    .ToListAsync(cancellationToken);
                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = passwordHash,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    Roles = roles
                };

                await userRepository.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return _mapper.Map<Response>(user);
            }
        }
    }
}

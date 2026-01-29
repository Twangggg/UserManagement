using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Common.Exceptions;
using UserManagement.Application.Common.Mappings;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Features.Users.Commands.UpdateUser
{
    public class UpdateUser
    {
        public record Command(
            int Id,
            string Username,
            string Email,
            string Password,
            List<int> RoleIds) : IRequest<Response>;
        public class Validator : AbstractValidator<Command>
        {
            public Validator()
            {
                RuleFor(x => x.Id).NotEmpty().GreaterThan(0);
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

                var user = await query.FirstOrDefaultAsync(u => u.Id == request.Id);
                if (user == null)
                {
                    throw new BusinessException("This account is invalid");
                }
                var usernameExist = await query.AnyAsync(
                    u => u.Username == request.Username && u.Id != request.Id && !u.IsDeleted);

                if (usernameExist)
                {
                    throw new BusinessException("Username already exist");
                }

                var emailExist = await query.AnyAsync(
                    u => u.Email == request.Email && u.Id != request.Id && !u.IsDeleted);

                if (emailExist)
                {
                    throw new BusinessException("Email already exist");
                }

                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                var roles = await _unitOfWork.Repository<Role>().Query()
                    .Where(r => request.RoleIds.Contains(r.Id))
                    .ToListAsync(cancellationToken);
                user.Username = request.Username;
                user.Email = request.Email;
                user.PasswordHash = passwordHash;
                user.Roles = roles;
                user.UpdatedAt = DateTime.UtcNow;

                userRepository.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return _mapper.Map<Response>(user);
            }
        }
    }
}

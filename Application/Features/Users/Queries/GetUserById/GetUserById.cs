using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Common.Exceptions;
using UserManagement.Application.Common.Mappings;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Features.Users.Queries.GetUserById
{
    public class GetUserById
    {
        public record Query(int Id) : IRequest<Response>;

        public class Validator : AbstractValidator<Query>
        {
            public Validator()
            {
                RuleFor(u => u.Id)
                    .NotEmpty().WithMessage("You must choose a account")
                    .GreaterThan(-1).WithMessage("UserId must be positive");
            }
        }

        public class Response : IMapFrom<User>
        {
            public int Id { get; set; }
            public string Username { get; set; } = null!;
            public string Email { get; set; } = null!;
            public bool IsActive { get; set; }
            public DateTime CreatedAt { get; set; }
            public List<string> Roles { get; set; } = new();

            public void Mapping(Profile profile)
            {
                profile.CreateMap<User, Response>()
                    .ForMember(d => d.Roles, opt => opt.MapFrom(s => s.Roles.Select(r => r.Name).ToList()));
            }
        }

        public class Handler : IRequestHandler<Query, Response>
        {
            private readonly IMapper _mapper;
            private readonly IUnitOfWork _unitOfWork;

            public Handler(IMapper mapper, IUnitOfWork unitOfWork)
            {
                _mapper = mapper;
                _unitOfWork = unitOfWork;
            }
            public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
            {
                var user = await _unitOfWork.Repository<User>().Query()
                    .AsNoTracking()
                    .Where(u => u.Id == request.Id)
                    .ProjectTo<Response>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(cancellationToken);

                if (user == null)
                {
                    throw new BusinessException("This account is invalid");
                }

                return _mapper.Map<Response>(user);
            }
        }
    }
}

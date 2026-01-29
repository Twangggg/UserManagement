using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using System.Linq.Expressions;
using UserManagement.Application.Common.Mappings;
using UserManagement.Application.Common.Pagination;
using UserManagement.Application.Extensions;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Features.Users.Queries.GetUsers
{
    public class GetUsers
    {
        public record Query(PaginationParams Pagination) : IRequest<PagedResult<Response>>;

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

        public class Handler : IRequestHandler<Query, PagedResult<Response>>
        {
            private readonly IUnitOfWork _unitOfWork;
            private readonly IMapper _mapper;

            public Handler(
                IUnitOfWork unitOfWork,
                IMapper mapper)
            {
                _unitOfWork = unitOfWork;
                _mapper = mapper;
            }

            public async Task<PagedResult<Response>> Handle(Query request, CancellationToken cancellationToken)
            {
                var query = _unitOfWork.Repository<User>().Query();

                var sortMapping = new Dictionary<string, Expression<Func<User, object>>>
                {
                    {"username" , u => u.Username},
                    {"email", u => u.Email},
                    {"date", u => u.CreatedAt }
                };

                query = query.ApplySorting(
                    request.Pagination.SortBy,
                    request.Pagination.IsDescending,
                    sortMapping,
                    u => u.Id);

                return await query
                    .ProjectTo<Response>(_mapper.ConfigurationProvider)
                    .ToPagedResultAsync(request.Pagination);
            }
        }
    }
}

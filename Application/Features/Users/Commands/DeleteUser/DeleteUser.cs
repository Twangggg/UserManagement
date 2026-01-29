using AutoMapper;
using MediatR;
using UserManagement.Application.Common.Mappings;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Features.Users.Commands.DeleteUser
{
    public class DeleteUser
    {
        public record Command(int Id) : IRequest<Resposne>;
        public class Resposne : IMapFrom<User>
        {
            public int Id;
        }

        public class Handler : IRequestHandler<Command, Resposne>
        {
            private readonly IUnitOfWork _unitOfWork;
            private readonly IMapper _mapper;

            public Handler(IUnitOfWork unitOfWork, IMapper mapper)
            {
                _unitOfWork = unitOfWork;
                _mapper = mapper;
            }

            public async Task<Resposne> Handle(Command request, CancellationToken cancellationToken)
            {
                var userRepository = _unitOfWork.Repository<User>();
                var query = userRepository.Query();

                var user = query.FirstOrDefault(u => u.Id == request.Id && !u.IsDeleted);
                if (user == null)
                {
                    throw new Exception("This account is not found");
                }

                user.IsDeleted = true;
                user.UpdatedAt = DateTime.UtcNow;

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return _mapper.Map<Resposne>(user);
            }
        }
    }
}

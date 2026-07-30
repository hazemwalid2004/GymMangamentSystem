using AutoMapper;
using GymManagmentSystem.BLL.Commen;
using GymManagmentSystem.BLL.Services.Interfaces;
using GymManagmentSystem.BLL.ViewModels.SessionViewModel;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace GymManagmentSystem.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper) 
        {
           _unitOfWork = unitOfWork;
           _mapper = mapper;
        }
        public Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var Sessions = await _unitOfWork._sessionRepository.GetAllSessionsWitTrainerAndCategoryAsync(ct: ct);
            if(Sessions?.Any()!=true)
            {
                return null;
            }
            Sessions=Sessions.OrderByDescending(s => s.StartDate);
            var mappedSessions = _mapper.Map<IEnumerable<SessionViewModel>>(Sessions);

            foreach (var session in mappedSessions)
            {
                session.AvailableSlots = session.Capacity - (await _unitOfWork._sessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct));
            }
            return mappedSessions;


        }

        public Task<IEnumerable<CategorySelectViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<SessionViewModel?> GetSessionByIdAsync(int SessionId, CancellationToken ct = default)
        {
            var Session = await _unitOfWork._sessionRepository.GetSessionWitTrainerAndCategoryAsync(SessionId,ct);
            if (Session == null) return null;
            var MappedSession=_mapper.Map<session,SessionViewModel>(Session);
            MappedSession.AvailableSlots= MappedSession.Capacity - (await _unitOfWork._sessionRepository.GetCountOfBookedSlotsAsync(Session.Id, ct));
            return MappedSession;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int Sessionid, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<session>()
                  .GetByIdAsync(Sessionid);

            if (session is null) return null;

            if (!await IsSessionAvaiableForUdpatingAsync(session, ct))
                return null;

            return _mapper.Map<UpdateSessionViewModel>(session);
        }
        #region Methods
        private async Task<bool> IsSessionAvaiableForUdpatingAsync(session session, CancellationToken ct = default)
        {
            if (session.StartDate <= DateTime.Now) return false;

            var booked = await _unitOfWork._sessionRepository
                .GetCountOfBookedSlotsAsync(session.Id, ct);

            return booked == 0;
        }
        #endregion

        public Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result> RemoveSessionAsync(int Sessionid, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}

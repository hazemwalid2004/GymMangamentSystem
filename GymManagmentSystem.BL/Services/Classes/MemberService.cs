using GymManagmentSystem.BLL.Services.Interfaces;
using GymManagmentSystem.BLL.ViewModels.MemberViewModel;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _memberrepository;
        private readonly IGenericRepository<MemberShip> _membershipRepository;
        private readonly IGenericRepository<Plan> _planRepository;
        private readonly IGenericRepository<HealthRecord> _healthRecordRepository;
        private readonly IGenericRepository<Booking> _bookingRepository;

        public MemberService(IGenericRepository<Member> Memberrepository,IGenericRepository<MemberShip> MembershipRepository
            ,IGenericRepository<Plan> planRepository,IGenericRepository<HealthRecord> HealthRecordRepository
            ,IGenericRepository<Booking>bookingRepository )
        {
            _memberrepository = Memberrepository;
            _membershipRepository = MembershipRepository;
            _planRepository = planRepository;
            _healthRecordRepository = HealthRecordRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var emailExits=await _memberrepository.AnyAsync(x=>x.Email==model.Email,ct);
            var PhoneExits = await _memberrepository.AnyAsync(x => x.phone == model.Phone, ct);
            if (emailExits || PhoneExits)
            {
                return false;
            }
            var member = new Member()
            {
                Name = model.Name,
                Email = model.Email,
                phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Address = new Address()
                {
                    BuildingNumber = model.BuildingNumber,
                    City = model.City,
                    Street = model.Street
                },
                healthRecord = new HealthRecord()
                {
                    bloodType = model.HealthRecordViewModel.BloodType,
                    height = model.HealthRecordViewModel.Height,
                    weight = model.HealthRecordViewModel.Weight
                }
            };
            var result = await _memberrepository.AddAsync(member);
            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberrepository.GetAllAsync(ct:ct);
            if (!members.Any())
            {
                return [];
            }
            var membersViewModel = members.Select(x => new MemberViewModel()
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.phone,
                Photo = x.photo,
                Gender = x.Gender.ToString()
            });
            return membersViewModel;

        }

        public async Task<MemberViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var Member = await _memberrepository.GetByIdAsync(memberId,ct);
            if (Member is null) return null;
            var ViewModel = new MemberViewModel()
            {
                Name = Member.Name,
                Email = Member.Email,
                Phone = Member.phone,
                DateOfBirth = Member.DateOfBirth.ToShortDateString(),
                Gender = Member.Gender.ToString(),
                Address = $"{Member.Address.BuildingNumber}-{Member.Address.Street}-{Member.Address.City}"
            };
            var ActiveMemberShip = await _membershipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.Enddate > DateTime.Now, ct:ct);
            if (ActiveMemberShip is not null)
            {
                var ActivePlan = await _planRepository.GetByIdAsync(ActiveMemberShip.PlanId, ct);
                ViewModel.PlanName = ActivePlan?.Name;
                ViewModel.MemberShipStartDate = ActiveMemberShip.createdAt.ToShortDateString();
                ViewModel.MemberShipEndDate= ActiveMemberShip.Enddate.ToShortDateString();
            }
            return ViewModel;
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId, CancellationToken ct = default)
        {
            var Record = await _healthRecordRepository.FirstOrDefaultAsync(x => x.memberId == memberId, ct: ct);
            if (Record is null) return null;
            else
            {
                return new HealthRecordViewModel()
                {
                    Weight = Record.weight,
                    BloodType = Record.bloodType,
                    Height = Record.height,
                    Note = Record.Note
                };

            }
        }

        public async Task<MemberToUpdateViewModel?> GetMembertoUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var Member = await _memberrepository.GetByIdAsync(memberId, ct: ct);
            if (Member is null) return null;
            else
            {
                return new MemberToUpdateViewModel()
                {
                    Name = Member.Name,
                    Email = Member.Email,
                    Phone = Member.phone,
                    Street = Member.Address.Street,
                    City = Member.Address.City,
                    BuildingNumber = Member.Address.BuildingNumber,
                    Photo = Member.photo
                };
            }
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var Member = await _memberrepository.GetByIdAsync(id, ct);
            if (Member is null) return false;
            var HasFutureSessions=await _bookingRepository.AnyAsync(b=>b.memberId==id&&b.session.StartDate>DateTime.Now, ct); 
            if (HasFutureSessions) return false;
            var result = await _memberrepository.DeleteAsync(Member);
            return result > 0;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var Member = await _memberrepository.GetByIdAsync(id, ct);
            if (Member is null) return false;
            if (await _memberrepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct)) return false;
            if (await _memberrepository.AnyAsync(m => m.phone == model.Phone && m.Id != id, ct)) return false;
            Member.Email= model.Email;
            Member.phone= model.Phone;
            Member.Address.City = model.City;
            Member.Address.BuildingNumber= model.BuildingNumber;
            Member.Address.Street = model.Street;
            Member.UpdatedAt = DateTime.Now;
            var result = await _memberrepository.UpdateAsync(Member);
            return result >0 ? true : false;

        }
    }
}

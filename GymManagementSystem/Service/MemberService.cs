using GymManagementSystem.Service.Contracts;
using GymManagementSystem.ViewModels.MemberViewModels;

using GymManagementSystem.Contexts;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Entities;
using AutoMapper;
namespace GymManagementSystem.Service
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;    
        private readonly IMapper _mapper;
        private readonly IMembership _membershipRepository;
        private readonly IAttachmentService _attachment;


        private const String PhotosFolder = "MemebersPhotos";

        public MemberService(IMemberRepository memberRepository ,  IMapper mapper , IMembership membershipRepository , IAttachmentService attachment)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
            _attachment = attachment;
        }



        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct)
        {
            var Members = await _memberRepository.GetAllAsync(ct : ct);
            return _mapper.Map<IEnumerable<MemberViewModel>>(Members);



        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int id, CancellationToken ct)
        {
            var member= await _memberRepository.GetMemberByIdWithActiveOrUpcomingMembershipAsync(id, ct);

            if (member is null)
                return null;

 
            return _mapper.Map<MemberDetailsViewModel>(member);
        }


        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct)
        {
            //Bv age>16 , email , phone unique

            var oldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
            if(!oldEnough)
            {
                return false;
            }

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email || m.Phone == model.Phone, ct))
                return false;

            //cut the IFormFile to Bytes to passed to upload
            var photoInputStream = model.Photofile.OpenReadStream();
            var PhotoName = await _attachment.UpdateAsync(photoInputStream, model.Photofile.FileName, PhotosFolder, ct);
            if(String.IsNullOrEmpty(PhotoName))
            {
                return false;
            }


            //mapping to entity
            var memberEntity = _mapper.Map<Member>(model);
            memberEntity.Photo = PhotoName;


            //add to db using repo

            var result = await _memberRepository.AddAsync(memberEntity, ct);
            return result > 0;

            

        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct)
        {
            //recieve member 
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, ct: ct);

            //bv if null return null 
            if (member is null) return null;

            //mapping to update view model and return it 
            
            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct)
        {
            // retreive from db
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, true ,ct );

            //bv (not null , email , phone must be unique)
            if(member is null) return false;

            if(await _memberRepository.AnyAsync(m=> m.Email == model.Email && m.Id != id, ct))
                return false;
            if (await _memberRepository.AnyAsync(m=> m.Phone == model.Phone && m.Id != id, ct))
                return false;

            member.UpdatedAt = DateTime.UtcNow;
            //mapping to entity and return true if success else false
            _mapper.Map(model, member);

            return await _memberRepository.UpdateAsync(ct) > 0;

        }

        public async Task<bool> RemoveMemberAsync(int id , CancellationToken ct)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, true, ct);

            if (member is null) return false;
            if (await _membershipRepository.AnyPlanAsync(ms => ms.MemberId == id && ms.EndDate > DateTime.UtcNow, ct)) 
            return false;

            var Result = await _memberRepository.DeleteAsync(member, ct);
            return Result > 0;

        }
    }
}

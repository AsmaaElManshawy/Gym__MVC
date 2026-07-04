using AutoMapper;
using GymSystem.BLL.ViewModels.MembershipVMs;
using GymSystem.BLL.ViewModels.MembersVMs;
using GymSystem.BLL.ViewModels.PlansVMs;
using GymSystem.BLL.ViewModels.SessionsVMs;
using GymSystem.BLL.ViewModels.TrainersVMs;
using GymSystem.DAL.Models;

namespace GymSystem.BLL.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberProfiles();
            SessionProfiles();
            PlanProfiles();
            TrainerProfiles();
            MembershipProfiles();
            //BookingProfiles();
        }

        private void MemberProfiles() 
        {

            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuldingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()));

            CreateMap<HealthRecordViewModel, HealthRecord>().ReverseMap();

            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.BuldingNumber, opt => opt.MapFrom(src => src.Address.BuldingNumber));

            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address = new Address
                    {
                        BuldingNumber = src.BuldingNumber,
                        City = src.City,
                        Street = src.Street
                    };
                    dest.UpdatedAt = DateTime.Now;
                });

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    BuldingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street,
                }))
                .ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => src.HealthRecordViewModel))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));
        }
        private void SessionProfiles() 
        {

            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.AvailableSlots, opt => opt.Ignore());

            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();

            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>();
        }
        private void PlanProfiles() 
        {
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>().ForMember(dest => dest.PlanName , opt => opt.MapFrom(src => src.Name));
            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.PlanName))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now));

        }
        private void MembershipProfiles()
        {
            CreateMap<Membership, MemberShipForMemberViewModel>()
                     .ForMember(dist => dist.MemberName, Option => Option.MapFrom(Src => Src.Member.Name))
                     .ForMember(dist => dist.PlanName, Option => Option.MapFrom(Src => Src.Plan.Name))
                     .ForMember(dist => dist.StartDate, Option => Option.MapFrom(X => X.CreatedAt));

            CreateMap<Membership, MemberShipViewModel>()
               .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
               .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
               .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.CreatedAt));

            CreateMap<CreateMemberShipViewModel, Membership>();
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();

        }
        private void TrainerProfiles() 
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuldingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    BuldingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street,
                }));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuldingNumber));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address = new Address
                    {
                        BuldingNumber = src.BuildingNumber,
                        City = src.City,
                        Street = src.Street
                    };
                    dest.UpdatedAt = DateTime.Now;
                });
        }
        //private void BookingProfiles()
        //{
        //    CreateMap<CreateBookingViewModel, Booking>()
        //        .ForMember(dest => dest.IsAttended, opt => opt.MapFrom(src => false))
        //        .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));

        //    //CreateMap<Booking, MemberForSessionViewModel>()
        //    //    .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
        //    //    .ForMember(dest => dest.BookingDate, opt => opt.MapFrom(src => src.CreatedAt.ToString("yyyy-MM-dd HH:mm")));
        //}

    }
}

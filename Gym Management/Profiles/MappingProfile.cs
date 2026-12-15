using AutoMapper;
using Gym_Management.Entites;
using Gym_Management.ViewModels.Members;
using Gym_Management.ViewModels.MemberShips;
using Gym_Management.ViewModels.Plans;
using Gym_Management.ViewModels.Sessions;
using Gym_Management.ViewModels.Trainers;

namespace Gym_Management.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberShip();
            MapTrainer();
            MapPlan();
            MapSession();

        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
    ;
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.City}"))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(S => S.DateOfBirth.ToString()))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().Plan.Name : null))
                .ForMember(D => D.MemberShipStatus, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().Status : null))
                .ForMember(D => D.MemberShipStartDate, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().StartDate.ToString() : null))
                .ForMember(D => D.MemberShipEndDate, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().EndDate.ToString() : null))
                ;
            CreateMap<Member, EditMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                ;
            CreateMap<CreateMembreViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address()
                {
                    BuildingNumber = S.BuildingNumber,
                    City = S.City,
                    Street = S.Street
                }))
                ;
            CreateMap<EditMemberViewModel, Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdateAt = DateTime.Now;
                })
                ;
        }
        private void MapMemberShip()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plan.Name))
            ;
            CreateMap<Member, MemberSelectViewModel>();
            CreateMap<Plan, PlanSelectViewModel>();
        }
        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
    .ForMember(
        dest => dest.TrainerName,
        opt => opt.MapFrom(src => src.Trainer.Name)
    );
            CreateMap<Session, SessionDetailsViewModel>()
    .ForMember(
        dest => dest.TrainerName,
        opt => opt.MapFrom(src => src.Trainer.Name)
    );
            CreateMap<Session, EditSessionViewModel>();
            CreateMap<EditSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<CreateSessionViewModel, Session>();
        }
        private void MapTrainer()
        {
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address()
                    {
                        BuildingNumber = S.BuildingNumber,
                        City = S.City,
                        Street = S.Street
                    }))
                .ForMember(D=>D.Speciality,opt=>opt.MapFrom(S=>S.Specialties.ToString()))
                .ForMember(D=>D.DateOfBirth,opt=>opt.MapFrom(S=>S.DateOfBirth.ToString()))
                .ForMember(D=>D.Gender,opt=>opt.MapFrom(S=>S.Gender.ToString()))
                ;
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(D => D.Speciality, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.City}"))
                ;
            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.City}"))
                .ForMember(D=>D.DateOfBirth,opt=>opt.MapFrom(S=>S.DateOfBirth.ToString()))
                .ForMember(D=>D.HireDate,opt=>opt.MapFrom(S=>S.CreatedAt.ToString()))
                ;
            CreateMap<Trainer, EditTrainerViewModel>()
                .ForMember(D=>D.BuildingNumber,opt=>opt.MapFrom(S=>S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                ;
            CreateMap<EditTrainerViewModel, Trainer>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdateAt = DateTime.Now;
                });
        }
        private void MapPlan()
        {
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, EditPlanViewModel>()
                .ForMember(D=>D.PlanName,opt=>opt.MapFrom(S=>S.Name))
                ;
            CreateMap<EditPlanViewModel, Plan>()
                .AfterMap((src, dest) =>
                {
                    dest.UpdateAt = DateTime.Now;
                });
        }
    }
}

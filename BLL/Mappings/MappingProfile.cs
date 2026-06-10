using AutoMapper;
using BLL.DTOs;
using DAL.Entities;

namespace BLL.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ── Member ────────────────────────────────────────────────────────
            CreateMap<Member, MemberDto>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber))
                .ForMember(d => d.HealthRecord,   o => o.MapFrom(s => s.HealthRecord));

            CreateMap<HealthRecord, HealthRecordDto>();

            // ── Trainer ───────────────────────────────────────────────────────
            CreateMap<Trainer, TrainerDto>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber));

            // ── Plan ──────────────────────────────────────────────────────────
            CreateMap<Plan, PlanDto>();

            // ── Session ───────────────────────────────────────────────────────
            CreateMap<Session, SessionDto>()
                .ForMember(d => d.TrainerName,  o => o.MapFrom(s => s.Trainer != null ? s.Trainer.Name : ""))
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.CategoryName : ""))
                .ForMember(d => d.BookedCount,  o => o.MapFrom(s => s.Bookings != null ? s.Bookings.Count : 0));

            // ── Membership ────────────────────────────────────────────────────
            CreateMap<Membership, MembershipDto>()
                .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member != null ? s.Member.Name : ""))
                .ForMember(d => d.PlanName,   o => o.MapFrom(s => s.Plan   != null ? s.Plan.Name   : ""))
                .ForMember(d => d.Status,     o => o.MapFrom(s => s.Status));

            // ── Booking ───────────────────────────────────────────────────────
            CreateMap<Booking, BookingDto>()
                .ForMember(d => d.MemberName,  o => o.MapFrom(s => s.Member  != null ? s.Member.Name        : ""))
                .ForMember(d => d.SessionDesc, o => o.MapFrom(s => s.Session != null ? s.Session.Description : ""));
        }
    }
}

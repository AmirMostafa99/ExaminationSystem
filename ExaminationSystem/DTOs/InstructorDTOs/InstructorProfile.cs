using AutoMapper;
using ExaminationSystem.Models;
using ExaminationSystem.ViewModels.Instructor;

namespace ExaminationSystem.DTOs.InstructorDTOs
{
    public class InstructorProfile : Profile
    {
        public InstructorProfile()
        {
            // Entity ↔ DTO (Read)
            CreateMap<Instructor, InstructorReadDto>();

            // Create: DTO ↔ Entity
            CreateMap<InstructorCreateDto, Instructor>().ReverseMap();

            // Update: DTO -> Entity (ignore nulls)
            CreateMap<InstructorUpdateDto, Instructor>()
                .ForAllMembers(opt =>
                    opt.Condition((src, dest, srcMember) => srcMember != null));

            // DTO ↔ VM
            CreateMap<InstructorReadDto, InstructorReadVm>().ReverseMap();
            CreateMap<InstructorCreateVm, InstructorCreateDto>().ReverseMap();

            CreateMap<InstructorUpdateVm, InstructorUpdateDto>()
                .ForAllMembers(opt =>
                    opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}

using AutoMapper;
using ExaminationSystem.DTOs.CourseDTOs;
using ExaminationSystem.Models;
using ExaminationSystem.ViewModels.Course;

public class CourseProfile : Profile
{
    public CourseProfile()
    {
        // 1) Entity -> DTO (Read)
        CreateMap<Course, CourseReadDto>()
            .ForMember(dest => dest.CourseName,
                       opt => opt.MapFrom(src => src.Name));

        // 2) Create: DTO -> Entity و Entity -> DTO 
        CreateMap<CourseCreateDto, Course>()
            .ForMember(dest => dest.Name,
                       opt => opt.MapFrom(src => src.Name ?? src.Name))
            .ReverseMap();

        // 3) Update: DTO -> Entity 
        CreateMap<CourseUpdateDto, Course>()
            .ForAllMembers(opt =>
                opt.Condition((src, dest, srcMember) => srcMember != null));

        // 4) DTO ↔ VM
        CreateMap<CourseReadDto, CourseReadVm>()
            .ForMember(dest => dest.Name,
                       opt => opt.MapFrom(src => src.CourseName));

        CreateMap<CourseCreateVm, CourseCreateDto>().ReverseMap();

        CreateMap<CourseUpdateVm, CourseUpdateDto>()
            .ForAllMembers(opt =>
                opt.Condition((src, dest, srcMember) => srcMember != null));
    }
}

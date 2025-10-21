using AutoMapper;
using TO_DO.Application.DTOs;
using TO_DO.Domain.Entities;

namespace TO_DO.Application.Mappings;

/// <summary>
/// Perfil de AutoMapper para mapeo entre entidades y DTOs
/// </summary>
public class MappingProfile : Profile
{
    /// <summary>
    /// Constructor que configura los mapeos
    /// </summary>
    public MappingProfile()
    {
        // Mapeo de TaskItem a TaskDto
        CreateMap<TaskItem, TaskDto>();
        
        // Mapeo de CreateTaskDto a TaskItem
        CreateMap<CreateTaskDto, TaskItem>()
            .ForMember(Dest => Dest.Id, Opt => Opt.Ignore())
            .ForMember(Dest => Dest.CreatedAt, Opt => Opt.Ignore())
            .ForMember(Dest => Dest.CompletedAt, Opt => Opt.Ignore());
        
        // Mapeo de UpdateTaskDto a TaskItem (solo actualiza Title y Description)
        CreateMap<UpdateTaskDto, TaskItem>()
            .ForMember(Dest => Dest.Id, Opt => Opt.Ignore())
            .ForMember(Dest => Dest.CreatedAt, Opt => Opt.Ignore())
            .ForMember(Dest => Dest.CompletedAt, Opt => Opt.Ignore());
    }
}

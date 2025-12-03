
using AutoMapper;
using ProyectoBilaps.Domain.Entities;

namespace ProyectoBilaps.Application.DTOs;

public class MapProfile : Profile
{
    public MapProfile()
    {
        CreateMap<RegisterDto, User>();
        CreateMap<User, RegisterDto>();
        
        CreateMap<User, UserRegisterResponseDto>();
        CreateMap<UserRegisterResponseDto, User>();
        
        CreateMap<UserAuthResponseDto, User>();
        CreateMap<User, UserAuthResponseDto>();
    }
}
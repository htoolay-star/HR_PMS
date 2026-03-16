using AutoMapper;
using HR_PMS.Domain.Entities;
using HR_PMS.Shared.DTOs.AuthDtos;
using HR_PMS.Shared.DTOs.Cache;
using Microsoft.AspNetCore.Identity.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Domain.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Shared.DTOs.AuthDtos.RegisterRequest, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.PublicId, opt => opt.MapFrom(src => Guid.NewGuid()))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.AccountStatus, opt => opt.MapFrom(src => 1))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.IsOnline, opt => opt.MapFrom(src => false));

            CreateMap<UpdateUserRequest, User>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<User, UserCacheItem>()
                .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.UserRoleUsers.Select(ur => ur.Role.Name)))

                .ForMember(dest => dest.MaxRoleLevel, opt => opt.MapFrom(src =>
                    src.UserRoleUsers != null && src.UserRoleUsers.Any()
                    ? src.UserRoleUsers.Max(ur => ur.Role.RoleLevel)
                    : (byte)0));

            CreateMap<User, UserResponseDto>();
        }
    }
}

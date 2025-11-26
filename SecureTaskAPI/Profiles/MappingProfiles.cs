using AutoMapper;
using SecureTaskAPI.DataAccess.Entities;
using SecureTaskAPI.Models.DTOs;
using SecureTaskAPI.Models.DTOs.SecureTaskAPI.Models.DTOs;

namespace SecureTaskAPI.Profiles
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles() 
        {
            CreateMap<User, UserResponse>();
            CreateMap<TaskItem,TaskResponse>();
            CreateMap<CreateTask, TaskItem>();
        }
    }
}

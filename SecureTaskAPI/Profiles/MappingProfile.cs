using AutoMapper;
using SecureTaskAPI.DataAccess.Entities;
using SecureTaskAPI.Models.DTOs;

namespace SecureTaskAPI.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile() 
        {
            CreateMap<User, UserResponse>();
            CreateMap<TaskItem,TaskResponse>();
            CreateMap<CreateTask, TaskItem>();
        }
    }
}

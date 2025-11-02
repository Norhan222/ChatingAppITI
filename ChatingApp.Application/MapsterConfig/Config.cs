using ChatingApp.Application.Dtos;
using ChatingApp.Domain;
using ChatingApp.Domain.Utilities;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Application.MapsterConfig
{
    public class Config : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<AppUser, MemberDto>()
                .Map(dest => dest.Age, src => src.DateOfBirth.CalculateAge())
                .Map(dest => dest.ImageUrl, src => src.Photo.ImageUrl);

        }
    }
}

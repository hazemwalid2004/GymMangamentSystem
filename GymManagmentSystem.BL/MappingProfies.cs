using AutoMapper;
using GymManagmentSystem.BLL.ViewModels.SessionViewModel;
using GymManagmentSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.BLL
{
    public class MappingProfies:Profile
    {
        public MappingProfies()
        {
            MapsSession();

        }
        #region Session
        private void MapsSession()
        {
            CreateMap<session, SessionViewModel>() 
                .ForMember(dest=>dest.CategoryName,opt=>opt.MapFrom(src=>src.Category.categoryName))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.tranier.Name))
                .ForMember(dest => dest.AvailableSlots, opt => opt.Ignore());
            CreateMap<CreateSessionViewModel, session>();
            CreateMap<UpdateSessionViewModel, session>().ReverseMap();
            CreateMap<Tranier, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>();


        }
        #endregion
    }
}

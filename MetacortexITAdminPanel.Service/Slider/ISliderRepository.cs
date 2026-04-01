using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MetacortexITAdminPanel.Common;
using MetacortexITAdminPanel.Domain;

namespace MetacortexITAdminPanel.Service.Slider
{
    public interface ISliderRepository
    {
        public Task<Enums.StatusCode> AddSliderData(SliderDTO model, int adminUserId, string? imagePath = null);
        public SliderDTO? EditSliderData(int sliderId);
        public List<SliderDTO> GetSliderList();
        public Enums.StatusCode DeleteSlider(int sliderId, int adminUserId);
    }
}

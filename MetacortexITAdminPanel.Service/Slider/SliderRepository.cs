using MetacortexITAdminPanel.Common;
using MetacortexITAdminPanel.Common.Utility;
using MetacortexITAdminPanel.Domain;
using MetacortexITAdminPanel.Domain.DataContext;
using MetacortexITAdminPanel.Domain.DataModels;
using VinayakCorporation.Common.Utility;
namespace MetacortexITAdminPanel.Service.Slider
{
    public class SliderRepository : ISliderRepository
    {
        private readonly ApplicationDbContext _context;
        public SliderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Enums.StatusCode> AddSliderData(SliderDTO model,int adminUserId,string? imagePath = null)
        {
            try
            {
                SldSlider entity;
                bool isNew = !model.SliderId.HasValue || model.SliderId == 0;


                if (isNew)
                {
                    entity = new SldSlider
                    {
                        CreatedAt = DateTime.Now,
                        CreatedBy = adminUserId,
                        IsDeleted = false
                    };

                    _context.SldSliders.Add(entity);
                }

                else
                {
                    entity = _context.SldSliders
                        .FirstOrDefault(x => x.SliderId == model.SliderId && !x.IsDeleted);

                    if (entity == null)
                        return Enums.StatusCode.NotFound;

                    entity.ModifiedAt = DateTime.Now;
                    entity.ModifiedBy = adminUserId;
                }

                if (model.Thumbnail != null)
                {
                    string filePath = Path.Combine(DateTime.Now.ToString("yyyy"),
                                  DateTime.Now.ToString("yyyy-MM")).Replace("\\", "/");

                    var sliderImage = await FTPHelper.UploadFileToFTPHelper(
                    "", model.Thumbnail.FileName,
                        "",
                        model.Thumbnail);

                    entity.SliderImagePath = sliderImage;
                }
                else
                {
                    // File is not uploaded, retain old value or set empty
                    entity.SliderImagePath = entity.SliderImagePath ?? string.Empty;
                }
                entity.AlternateText = model.AltText;
                entity.Sequence = Convert.ToInt32(model.Sequence);

                _context.SaveChanges();

                return Enums.StatusCode.Ok;
            }
            catch
            {
                return Enums.StatusCode.ServerError;
            }
        }

        public SliderDTO? EditSliderData(int sliderId)
        {
            var data = (from slider in _context.SldSliders
                        where slider.IsDeleted != true
                        orderby slider.Sequence ascending
                        select new SliderDTO
                        {
                            SliderId = sliderId,
                            AltText = slider.AlternateText,
                            Sequence = slider.Sequence,
                            ThumbnailLink = CommonHelper.GetFullImagePath(slider.SliderImagePath)
                        }).FirstOrDefault();

            if (data == null)
                return null;

            return data;
        }
        public List<SliderDTO> GetSliderList()
        {
            var data = (from slider in _context.SldSliders
                        where slider.IsDeleted != true
                        orderby slider.Sequence ascending
                        select new SliderDTO
                        {
                            SliderId = slider.SliderId,
                            AltText = slider.AlternateText,
                            Sequence = slider.Sequence,
                            ThumbnailLink = CommonHelper.GetFullImagePath(slider.SliderImagePath)
                        }).ToList();
            return data;
        }

        public Enums.StatusCode DeleteSlider(int sliderId, int adminUserId)
        {
            try
            {
                var entity = _context.SldSliders.FirstOrDefault(x => x.SliderId == sliderId && !x.IsDeleted);
                if (entity == null)
                    return Enums.StatusCode.NotFound;
                entity.IsDeleted = true;
                entity.DeletedAt = DateTime.Now;
                entity.DeletedBy = adminUserId;
                _context.SaveChanges();

                return Enums.StatusCode.Ok;
            }
            catch
            {
                return Enums.StatusCode.ServerError;
            }
        }
    }
}
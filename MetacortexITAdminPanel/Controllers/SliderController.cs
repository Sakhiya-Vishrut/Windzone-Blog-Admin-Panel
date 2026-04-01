using Microsoft.AspNetCore.Mvc;
using MetacortexITAdminPanel.Common;
using MetacortexITAdminPanel.Domain;
using MetacortexITAdminPanel.Service.Slider;

namespace MetacortexITAdminPanel.Controllers
{
    public class SliderController : BaseController
    {
        private readonly ISliderRepository _sliderRepository;
        public SliderController(ISliderRepository sliderRepository)
        {
            _sliderRepository = sliderRepository;
        }
        public IActionResult Index()
        {
            var data = _sliderRepository.GetSliderList();
            return View(data);
        }
        public IActionResult SliderForm()
        {
            return View();
        }
        public async Task<IActionResult> AddSliderData(SliderDTO model)
        {
            try
            {
                var status = await _sliderRepository.AddSliderData(model, 1);
                if (status == Enums.StatusCode.NotFound)
                {
                    AddSweetAlertErrorPopup("Failed To add record!");
                }
                AddSweetAlertSuccessPopup("Record added successfully");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                AddSweetAlertErrorPopup("Exception Occurred!");
                return RedirectToAction("Index");
            }
        }
        public IActionResult EditSlider(int sliderId)
        {
            var sliderData = _sliderRepository.EditSliderData(sliderId);
            return View("SliderForm", sliderData);
        }

        public IActionResult DeleteSlider(int sliderId)
        {
            var result = _sliderRepository.DeleteSlider(sliderId, 1);

            return Json(new
            {
                success = result == Enums.StatusCode.Ok,
                message = result == Enums.StatusCode.Ok
                    ? "Slider deleted successfully."
                    : "Unable to delete slider."
            });
        }


    }
}

using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MetacortexITAdminPanel.Common;
using MetacortexITAdminPanel.Domain;
using MetacortexITAdminPanel.Service.MetaSection;

namespace MetacortexITAdminPanel.Controllers
{
    public class MetaSectionController : BaseController
    {
        private readonly IMetaSectionRepository _metaSectionRepository;
        public MetaSectionController(IMetaSectionRepository metaSectionRepository)
        {
            _metaSectionRepository = metaSectionRepository;
        }
        public IActionResult Index()
        {
            var data = _metaSectionRepository.GetMetaDetailsList();
            return View(data);
        }
        public IActionResult MetaSectionForm(int id)
        {
            MetaDetailsDTO model = new MetaDetailsDTO();
            model.PageID = id;
            return View(model);
        }

        public IActionResult GetMetaSectionDetailById(int id)
        {
            try
            {
                var data = _metaSectionRepository.GetMetaSectionDetailById(id);
                if (data == null)
                {
                    MetaDetailsDTO model = new MetaDetailsDTO();
                    model.PageID = id;
                    return View("MetaSectionForm", model);
                }
                return View("MetaSectionForm", data);
            }
            catch (Exception ex)
            {
                AddSweetAlertErrorPopup("Error Occurred while fetching meta section details");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> SubmitMetaSectionForm(MetaDetailsDTO model)
        {
            try
            {
                var status =await _metaSectionRepository.AddEditMetaSectionForm(model);
                if (status == Enums.StatusCode.Ok)
                {
                    AddSweetAlertSuccessPopup("Meta Section details updated successfully");
                    return RedirectToAction("Index");
                }
                AddSweetAlertErrorPopup("Failed to update meta section details");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                AddSweetAlertErrorPopup("Error Occurred while adding meta section details");
                return RedirectToAction("Index");
            }
        }

    }
}

using Microsoft.AspNetCore.Mvc;
using MetacortexITAdminPanel.Common;
using MetacortexITAdminPanel.Domain;
using MetacortexITAdminPanel.Service.Collection;

namespace MetacortexITAdminPanel.Controllers
{
    public class CollectionController : BaseController
    {
        private readonly ICollectionRepository _collectionRepository;
        public CollectionController(ICollectionRepository collectionRepository)
        {
            _collectionRepository = collectionRepository;
        }

        public IActionResult CollectionCategoryList()
        {
            var data = _collectionRepository.GetCollectionCategoryList();
            return View(data);
        }
        public IActionResult CollectionCategoryForm()
        {
            return View();
        }
        public IActionResult CollectionList()
        {
            try
            {
                var result = _collectionRepository.GetCollectionList();
                return View("CollectionList", result);
            }
            catch (Exception ex)
            {
                List<CollectionDTO> model = new();
                return View("CollectionList", model);
            }
        }
        public IActionResult CollectionForm()
        {
            CollectionDTO model = new CollectionDTO();
            model.CollectionCategoryDropdown = _collectionRepository.GetCollectionCategoryList();
            return View(model);
        }

        [HttpPost]
        public IActionResult SubmitCollectionCategory(CollectionCategoryDTO model)
        {
            try
            {
                _collectionRepository.AddEditCollectionCategory(model);
                return RedirectToAction("CollectionCategoryList");
            }
            catch (Exception ex)
            {
                AddSweetAlertErrorPopup("An error occurred while adding the collection category. Please try again.");
                return RedirectToAction("CollectionCategoryList");
            }
        }
        [HttpGet]
        public IActionResult GetCollectionCategoryById(int id)
        {
            try
            {
                var data = _collectionRepository.GetCollectionCategoryById(id);
                if (data == null)
                {
                    AddSweetAlertErrorPopup("Collection category not found.");
                }
                return View("CollectionCategoryForm", data);
            }
            catch (Exception ex)
            {
                AddSweetAlertErrorPopup("Exception Occurred!");
                return RedirectToAction("CollectionCategoryList");
            }
        }
        [HttpDelete]
        public IActionResult DeleteCollectionCategory(int id)
        {
            try
            {
                var isDeleted = _collectionRepository.DeleteCollectionCategory(id);

                if (isDeleted == Enums.StatusCode.Ok)
                {
                    return Json(new
                    {
                        success = true,
                        message = "Record deleted successfully."
                    });
                }

                return Json(new
                {
                    success = false,
                    message = "Unable to delete the record."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while deleting the collection category."
                });
            }
        }

        [HttpGet]
        public IActionResult GetCollectionById(int id)
        {
            try
            {
                var data = _collectionRepository.GetCollectionById(id);
                if (data == null)
                {
                    AddSweetAlertErrorPopup("Collection category not found.");
                    return RedirectToAction("CollectionList");
                }
                data.CollectionCategoryDropdown = _collectionRepository.GetCollectionCategoryList();
                return View("CollectionForm", data);
            }
            catch (Exception ex)
            {
                AddSweetAlertErrorPopup("Exception Occurred!");
                return RedirectToAction("CollectionList");
            }
        }
        
        public async Task<IActionResult> SubmitCollection(CollectionDTO model)
        {
            try
            {
                var result = await _collectionRepository.AddEditCollection(model);

                if (result != Enums.StatusCode.Ok)
                {
                    AddSweetAlertErrorPopup("An error occurred while saving the collection. Please try again.");
                    return RedirectToAction("CollectionList");
                }

                AddSweetAlertSuccessPopup("Collection saved successfully!");
                return RedirectToAction("CollectionList");
            }
            catch (Exception ex)
            {
                AddSweetAlertErrorPopup("Exception Occurred!");
                return RedirectToAction("CollectionList");
            }
        }

        public IActionResult DeleteCollection(int id)
        {
            try
            {
                var status = _collectionRepository.DeleteCollection(id);
                if (status == Enums.StatusCode.Ok)
                {
                    return Json(new
                    {
                        success = true,
                        message = "Record deleted successfully."
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = "Unable to delete the record."
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Exception Occurred while deleting record."
                });
            }
        }
    }
}
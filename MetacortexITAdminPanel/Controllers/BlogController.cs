using Microsoft.AspNetCore.Mvc;
using MetacortexITAdminPanel.ViewModels;
using MetacortexITAdminPanel.Domain;
using MetacortexITAdminPanel.Service.BlogCategory;
using MetacortexITAdminPanel.Common;
namespace MetacortexITAdminPanel.Controllers
{
    public class BlogController : BaseController
    {

        private readonly IBlogRepo _blogRepo;
        public BlogController(IBlogRepo blogRepo)
        {
            _blogRepo = blogRepo;
        }
        [HttpGet]
        [Route("AddBlogCategory")]
        public IActionResult AddBlogCategory()
        {
            BlogCategoryViewModel blogCategoryViewModel = new();
            return View("AddBlogCategory", blogCategoryViewModel);
        }
        [HttpPost]
        public IActionResult AddUpdateBlogCategory(BlogCategoryViewModel blogCategoryViewModel)
        {
            try
            {
                //_blogRepo.AddUpdateBlogCategoryRecord(blogCategoryViewModel.ToModel());
                AddSweetAlertSuccessPopup("Blog Category recorded successfully!");
                return RedirectToAction("GetBlogCategoryList");
            }
            catch (Exception ex)
            {
                AddSweetAlertErrorPopup("Server Error Occured!");
                return RedirectToAction("GetBlogCategoryList");
            }
        }
        [HttpGet]
        public IActionResult EditBlog(int blogId)
        {
            try
            {
                var blogRecord = _blogRepo.GetBlogById(blogId);
                return View("AddBlog", blogRecord);
            }
            catch (Exception ex)
            {
                AddSweetAlertErrorPopup("Server Error Occured!");
                return RedirectToAction("GetBlogCategoryList");
            }
        }

        [HttpPost]
        public bool DeleteBlogCategoryRecord(int BlogCategoryId)
        {
            try
            {
                //var blogDeleteStatus = _blogRepo.DeleteBlogCategoryRecord(BlogCategoryId);
                //if (blogDeleteStatus == 404)
                //{
                //    AddSweetAlertErrorPopup("Blog Category Record was not found!");
                //    return false;
                //}
                AddSweetAlertSuccessPopup("Blog Category Record Deleted Successfully!");
                return true;
            }
            catch
            {
                AddSweetAlertErrorPopup("Server Error Occured!");
                return false;
            }
        }

        [HttpGet]
        [Route("AddBlog")]
        public IActionResult AddBlog()
        {
            //blogViewModel.BlogCategories = _blogRepo.GetBlogCategoryList().ToModel();
            //blogViewModel.BlogList = _blogRepo.GetBlogOption();
            return View("AddBlog");
        }

        [HttpGet]
        [Route("BlogList")]
        public IActionResult BlogList()
        {
            try
            {
                var data = _blogRepo.GetNewsEventsList();
                return View("BlogList", data);
            }

            catch(Exception ex)
            {
                var data = new List<NewsEventDTO>();
                return View("BlogList", data);
            }
        }

        [HttpPost]
        public async Task<IActionResult> SubmitBlogRecord(NewsEventDTO model)
        {
            try
            {
                var status = await _blogRepo.SaveBlogAsync(model, 1);
                if (status == Enums.StatusCode.NotFound)
                    AddSweetAlertErrorPopup("Failed to updated record");
                return RedirectToAction("BlogList");
            }
            catch (Exception ex)
            {
                AddSweetAlertErrorPopup("Internal Server Error Occurred");
                return RedirectToAction("BlogList");
            }
        }

        //[HttpGet]
        //[Route("EditBlog")]
        //public IActionResult EditBlog(int blogId)
        //{
        //    //BlogViewModel blogViewModel =_blogRepo.GetBlogDetail(blogId).ToModel();
        //    //blogViewModel.BlogCategories = _blogRepo.GetBlogCategoryList().ToModel();
        //    //blogViewModel.BlogList = _blogRepo.GetBlogOption();
        //    //blogViewModel.SelectedCategoriesList = _blogRepo.GetSelectedCategoriesList(blogId);
        //    //blogViewModel.RecommendedBlogList = _blogRepo.GetRecommendedBlogsList(blogId);
        //    return View("AddBlog");
        //}

        //[HttpPost]
        //public async Task<IActionResult> SubmitBlogRecord(BlogViewModel blogViewModel)
        //{
        //    //await _blogRepo.AddUpdateBlogRecord(blogViewModel.ToModel());
        //    return RedirectToAction("BlogList");
        //}
        [HttpPost]
        public IActionResult DeleteBlogRecord(int blogId)
        {
            try
            {
                var isDeleted = _blogRepo.DeleteBlogRecord(blogId);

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
                    message = "Failed to delete the record."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while deleting the record."
                });
            }
        }
    }
}
//using Microsoft.AspNetCore.Antiforgery;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//using MetacortexITAdminPanel.Domain;
//using MetacortexITAdminPanel.Domain.DataModels;

//namespace MetacortexITAdminPanel.ViewModels
//{
//    public class BlogViewModel
//    {
//        public int BlogId { get; set; }
//        public string BlogTitle { get; set; }
//        public string? BlogContent { get; set; } 
//        public int AuthorId { get; set; }
//        public IFormFile? Thumbnail { get; set; }
//        public string ThumbnailLink {  get; set; }
//        public int Sequence { get; set; }
//        public string? Url { get; set; } 
//        public string? Technology { get; set; }
//        public string? MetaTitle { get; set; }
//        public IFormFile? MetaImage { get; set; }
//        public string MetaImageLink { get; set; }
//        public string? MetaDescription { get; set; }
//        public string? MetaKeywords { get; set; }
//        public DateTime? ScheduledDate { get; set; }
//        public string SelectedCategories { get; set; }
//        public List<int> SelectedCategoriesList { get; set; }
//        public Dictionary<int, int> SelectedRecommendations { get; set; }
//        public List<BlogOptionsDTO> RecommendedBlogList { get; set; }
//        public List<BlogCategoryViewModel> BlogCategories { get; set; }
//        public List<BlogOptionsDTO> BlogList {  get; set; }
//    }
//}
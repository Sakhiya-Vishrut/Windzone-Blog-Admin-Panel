//using AutoMapper;
//using Microsoft.AspNetCore.Mvc.ModelBinding;
//using MetacortexITAdminPanel.Domain;
//using MetacortexITAdminPanel.Domain.DataModels;
//using MetacortexITAdminPanel.ViewModels;

//namespace MetacortexITAdminPanel.Helper.Mapper.Mapper
//{
//    public static class BlogMapper
//    {

//        public static BlogBlogCategory ToModel(this BlogCategoryViewModel entity)
//        {
//            var config = new MapperConfiguration(cfg =>
//            {
//                cfg.CreateMap<BlogCategoryViewModel, BlogBlogCategory>();
//                cfg.CreateMap<BlogBlogCategory, BlogCategoryViewModel>();

//            });
//            IMapper mapper = config.CreateMapper();
//            return mapper.Map<BlogCategoryViewModel, BlogBlogCategory>(entity);
//        }

//        public static BlogCategoryViewModel ToModel(this BlogBlogCategory entity)
//        {
//            var config = new MapperConfiguration(cfg =>
//            {
//                cfg.CreateMap<BlogBlogCategory, BlogCategoryViewModel>();
//            });
//            IMapper mapper = config.CreateMapper();
//            return mapper.Map<BlogBlogCategory, BlogCategoryViewModel>(entity);
//        }
//        public static BlogViewModel ToModel(this BlogDetailDTO entity)
//        {
//            var config = new MapperConfiguration(cfg =>
//            {
//                cfg.CreateMap<BlogDetailDTO, BlogViewModel>();
//            });
//            IMapper mapper = config.CreateMapper();
//            return mapper.Map<BlogDetailDTO, BlogViewModel>(entity);
//        }
//        public static List<BlogCategoryViewModel> ToModel(this List<BlogBlogCategory> entity)
//        {
//            var config = new MapperConfiguration(cfg =>
//            {
//                cfg.CreateMap<BlogBlogCategory, BlogCategoryViewModel>();
//            });
//            IMapper mapper = config.CreateMapper();
//            return mapper.Map<List<BlogBlogCategory>, List<BlogCategoryViewModel>>(entity);
//        }
//        public static BlogDetailDTO ToModel(this BlogViewModel entity)
//        {
//            var config = new MapperConfiguration(cfg =>
//            {
//                cfg.CreateMap<BlogViewModel, BlogDetailDTO>().ReverseMap();
//            });
//            IMapper mapper = config.CreateMapper();
//            return mapper.Map<BlogViewModel, BlogDetailDTO>(entity);
//        }
//        public static List<BlogViewModel> ToModel(this List<BlogDetailDTO> entity)
//        {
//            var config = new MapperConfiguration(cfg =>
//            {
//                cfg.CreateMap<BlogDetailDTO, BlogViewModel>().ReverseMap();
//            });
//            IMapper mapper = config.CreateMapper();
//            return mapper.Map<List<BlogDetailDTO>, List<BlogViewModel>>(entity);
//        }
        
//    }
//}

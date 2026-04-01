using System.IO;
using System.Net;
using System.Numerics;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens.Configuration;
using OtpNet;
using MetacortexITAdminPanel.Common;
using MetacortexITAdminPanel.Common.DependencyInjection;
using MetacortexITAdminPanel.Common.Utility;
using MetacortexITAdminPanel.Domain;
using MetacortexITAdminPanel.Domain.DataContext;
using MetacortexITAdminPanel.Domain.DataModels;
using VinayakCorporation.Common.Utility;

namespace MetacortexITAdminPanel.Service.BlogCategory
{
    [TransientDependency(ServiceType = typeof(IBlogRepo))]

    public class BlogRepo : IBlogRepo
    {
        private readonly ApplicationDbContext _context;
        public string ftpServer = "168.231.120.235";
        public string ftpUsername = "passeroftpuser";
        public string ftpPassword = "Passero@#4523!";

        public BlogRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Enums.StatusCode> SaveBlogAsync(
        NewsEventDTO model,
        int adminUserId,
        string? thumbnailPath = null,
        string? ogImagePath = null,
        string? twitterImagePath = null
    )
        {
            BlgBlog entity;
            bool isNew = !model.BlogId.HasValue || model.BlogId == 0;

            // ============================
            // ADD
            // ============================
            if (isNew)
            {
                entity = new BlgBlog
                {
                    CreatedAt = DateTime.Now,
                    CreatedBy = adminUserId,
                    IsDeleted = false
                };

                _context.BlgBlogs.Add(entity);
            }
            // ============================
            // EDIT
            // ============================
            else
            {
                entity = _context.BlgBlogs
                    .FirstOrDefault(x => x.BlogId == model.BlogId && !x.IsDeleted);

                if (entity == null)
                    return Enums.StatusCode.NotFound;

                entity.ModifiedAt = DateTime.Now;
                entity.ModifiedBy = adminUserId;
            }

            // ============================
            // COMMON FIELD MAPPING
            // ============================

            entity.BlogTitle = model.BlogTitle;
            entity.BlogContent = model.BlogContent;

            // Files – overwrite only if new file uploaded
            if (!string.IsNullOrWhiteSpace(thumbnailPath))
                entity.ThumbnailPath = thumbnailPath;

            entity.ThumbnailAltText = model.ThumbnailAltText;

            entity.MetaTitle = model.MetaTitle;
            entity.MetaDescription = model.MetaDescription;
            entity.MetaKeywords = model.MetaKeywords;
            entity.CanonicalUrl = model.MetaUrl;

            entity.OgTitle = model.OgTitle;
            entity.OgDescription = model.OgDescription;

            if (!string.IsNullOrWhiteSpace(ogImagePath))
                entity.OgImagePath = ogImagePath;

            entity.TwitterCard = model.TwitterCard;
            entity.TwitterTitle = model.TwitterTitle;
            entity.TwitterDescription = model.TwitterDescription;
            entity.ModifiedAt = DateTime.Now;
            entity.ModifiedBy = adminUserId;

            if (model.Thumbnail != null)
            {
                string filePath = Path.Combine(DateTime.Now.ToString("yyyy"),
                              DateTime.Now.ToString("yyyy-MM")).Replace("\\", "/");

                var thubmnailImagePath =await FTPHelper.UploadFileToFTPHelper(
                "", model.Thumbnail.FileName,
                    "",
                    model.Thumbnail);
                entity.ThumbnailPath = thubmnailImagePath;
            }
            else
            {
                // File is not uploaded, retain old value or set empty
                entity.ThumbnailPath = entity.ThumbnailPath ?? string.Empty;
            }

            if (model.OgImage != null)
            {
                string filePath = Path.Combine(DateTime.Now.ToString("yyyy"),
                              DateTime.Now.ToString("yyyy-MM")).Replace("\\", "/");

                var MetaOgImagePath = await FTPHelper.UploadFileToFTPHelper(
                "", model.OgImage.FileName,
                    "",
                    model.OgImage);
                entity.OgImagePath = MetaOgImagePath;
            }
            else
            {
                // File is not uploaded, retain old value or set empty
                entity.OgImagePath = entity.OgImagePath ?? string.Empty;
            }

            if (model.TwitterImage != null)
            {
                string filePath = Path.Combine(DateTime.Now.ToString("yyyy"),
                              DateTime.Now.ToString("yyyy-MM")).Replace("\\", "/");

                var TwitterImagePath = await FTPHelper.UploadFileToFTPHelper(
                "", model.TwitterImage.FileName,
                    "",
                    model.TwitterImage);
                entity.TwitterImagePath = TwitterImagePath;
            }
            else
            {
                // File is not uploaded, retain old value or set empty
                entity.TwitterImagePath = entity.TwitterImagePath ?? string.Empty;
            }

            
            _context.SaveChanges();
            return Enums.StatusCode.Ok;
        }
        public List<NewsEventDTO> GetNewsEventsList()
        {
            var data = (from newsEvents in _context.BlgBlogs
                        where newsEvents.IsDeleted != true
                        orderby newsEvents.ModifiedAt descending
                        select new NewsEventDTO
                        {
                            BlogId = newsEvents.BlogId,
                            BlogTitle = newsEvents.BlogTitle
                        }).ToList();
            return data;
        }
        public NewsEventDTO GetBlogById(int blogId)
        {
            var data = (from newsEvents in _context.BlgBlogs
                        where newsEvents.IsDeleted != true && newsEvents.BlogId == blogId
                        select new NewsEventDTO
                        {
                            BlogId = newsEvents.BlogId,
                            BlogTitle = newsEvents.BlogTitle,
                            BlogContent = newsEvents.BlogContent??"",
                            ThumbnailLink = (newsEvents.ThumbnailPath),
                            ThumbnailAltText = newsEvents.ThumbnailAltText??"",
                            MetaTitle = newsEvents.MetaTitle,
                            MetaDescription = newsEvents.MetaDescription,
                            MetaKeywords = newsEvents.MetaKeywords,
                            MetaUrl = newsEvents.CanonicalUrl??"",
                            OgTitle = newsEvents.OgTitle,
                            OgDescription = newsEvents.OgDescription,
                            OgImageLink = (newsEvents.OgImagePath),
                            TwitterCard = newsEvents.TwitterCard??"",
                            TwitterTitle = newsEvents.TwitterTitle,
                            TwitterDescription = newsEvents.TwitterDescription,
                            TwitterImageLink = (newsEvents.TwitterImagePath)
                        }).FirstOrDefault();
            return data;
        }

        public Enums.StatusCode DeleteBlogRecord(int blogId)
        {
            var record = _context.BlgBlogs.FirstOrDefault(x => x.BlogId == blogId);
            if (record != null)
            {
                record.IsDeleted = true;
                record.DeletedAt = DateTime.Now;
                record.DeletedBy = 1;
                _context.BlgBlogs.Update(record);
                _context.SaveChanges();
                return Enums.StatusCode.Ok;
            }
            return Enums.StatusCode.NotFound;
        }

        //public static string SanitizeFileName(string fileName)
        //{
        //    return Path.GetFileName(fileName)
        //               .Replace(" ", "_") // Optional: replace spaces
        //               .Replace("\"", "") // remove double quotes
        //               .Replace("'", "")
        //               .Replace(":", "")
        //               .Replace("?", "")
        //               .Replace("<", "")
        //               .Replace(">", "")
        //               .Replace("|", "")
        //               .Replace("*", "");
        //}
        public static string GetTimestamp(DateTime value)
        {
            return value.ToString("yyyyMMddHHmmssffff");
        }

        //public async Task AddUpdateBlogRecord(BlogDetailDTO blogDetailDTO)
        //{
        //    if (blogDetailDTO.BlogId != default)
        //    {
        //        BlogBlog blogRecord = _context.BlogBlogs.FirstOrDefault(blog => blog.BlogId == blogDetailDTO.BlogId);
        //        if (blogRecord != null)
        //        {
        //            blogRecord.BlogTitle = blogDetailDTO.BlogTitle;
        //            blogRecord.BlogContent = blogDetailDTO.BlogContent;
        //            blogRecord.MetaTitle = blogDetailDTO.MetaTitle;
        //            blogRecord.MetaDescription = blogDetailDTO.MetaDescription;
        //            blogRecord.Url = blogDetailDTO.Url;
        //            blogRecord.ModifiedBy = 1;
        //            blogRecord.ModifiedDate = DateTime.Now;
        //            blogRecord.Thumbnail = blogDetailDTO.ThumbnailLink;
        //            _context.BlogBlogs.Update(blogRecord);
        //            _context.SaveChanges();



        //            if (blogDetailDTO.Thumbnail != null)
        //            {
        //                string fileName = SanitizeFileName(blogDetailDTO.Thumbnail.FileName);
        //                string remoteFilePath = "/" + GetTimestamp(DateTime.Now) + "-" + fileName;
        //                string url = "ftp://ftp.uniqueconsumerservices.com/" + remoteFilePath;
        //                string ftpurl = "https://eembranding.com/blog-images/" + remoteFilePath;
        //                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
        //                request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
        //                request.Method = WebRequestMethods.Ftp.UploadFile;

        //                using (Stream ftpStream = request.GetRequestStream())
        //                {
        //                    blogDetailDTO.Thumbnail.CopyTo(ftpStream);
        //                }

        //                using (FtpWebResponse response = (FtpWebResponse)await request.GetResponseAsync())
        //                {
        //                    blogRecord.Thumbnail = ftpurl;
        //                }
        //            }

        //            blogRecord.MetaKeywords = blogDetailDTO.MetaKeywords;
        //            blogRecord.MetaTitle = blogDetailDTO.MetaTitle;
        //            _context.BlogBlogs.Update(blogRecord);
        //            _context.SaveChanges();
        //        }
        //    }
        //    else
        //    {
        //        BlogBlog blogRecord = new();
        //        blogRecord.BlogTitle = blogDetailDTO.BlogTitle;
        //        blogRecord.BlogContent = blogDetailDTO.BlogContent;
        //        blogRecord.MetaTitle = blogDetailDTO.MetaTitle;
        //        blogRecord.MetaDescription = blogDetailDTO.MetaDescription;
        //        blogRecord.Url = blogDetailDTO.Url;
        //        blogRecord.Thumbnail = blogDetailDTO.ThumbnailLink;

        //        blogRecord.CreatedBy = 1;
        //        blogRecord.CreatedDate = DateTime.Now;
        //        blogRecord.ModifiedBy = 1;
        //        blogRecord.ModifiedDate = DateTime.Now;

        //        _context.BlogBlogs.Add(blogRecord);
        //        _context.SaveChanges();

        //        var filepath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Content", "Blogs", blogRecord.BlogId.ToString());
        //        if (blogDetailDTO.Thumbnail != null)
        //        {
        //            string fileName = SanitizeFileName(blogDetailDTO.Thumbnail.FileName);
        //            string remoteFilePath = "/" + GetTimestamp(DateTime.Now) + "-" + fileName; // Change this path if needed
        //            string url = "ftp://ftp.uniqueconsumerservices.com/" + remoteFilePath;
        //            string ftpurl = "https://eembranding.com/blog-images/" + remoteFilePath;
        //            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
        //            request.Credentials = new NetworkCredential("blog@eembranding.com", "blog@1234567890@");
        //            request.Method = WebRequestMethods.Ftp.UploadFile;

        //            using (Stream ftpStream = request.GetRequestStream())
        //            {
        //                blogDetailDTO.Thumbnail.CopyTo(ftpStream);
        //            }


        //            using (FtpWebResponse response = (FtpWebResponse)await request.GetResponseAsync())
        //            {
        //                blogRecord.Thumbnail = ftpurl;
        //            }
        //        }
        //        if (blogDetailDTO.MetaImage != null)
        //        {
        //            string fileName = SanitizeFileName(blogDetailDTO.Thumbnail.FileName);
        //            string remoteFilePath = "/" + GetTimestamp(DateTime.Now) + "-" + fileName; // Change this path if needed
        //            string url = "ftp://ftp.uniqueconsumerservices.com/" + remoteFilePath;
        //            string ftpurl = "https://eembranding.com/blog-images/" + remoteFilePath;
        //            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
        //            request.Credentials = new NetworkCredential("blog@eembranding.com", "blog@1234567890@");
        //            request.Method = WebRequestMethods.Ftp.UploadFile;

        //            using (Stream ftpStream = request.GetRequestStream())
        //            {
        //                blogDetailDTO.Thumbnail.CopyTo(ftpStream);
        //            }


        //            using (FtpWebResponse response = (FtpWebResponse)await request.GetResponseAsync())
        //            {
        //                blogRecord.Thumbnail = ftpurl;
        //            }
        //        }
        //        _context.BlogBlogs.Update(blogRecord);
        //        _context.SaveChanges();
        //    }
        //}



    }
}


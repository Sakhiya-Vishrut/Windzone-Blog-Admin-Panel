using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MetacortexITAdminPanel.Common;
using MetacortexITAdminPanel.Domain;
using MetacortexITAdminPanel.Domain.DataModels;

namespace MetacortexITAdminPanel.Service.BlogCategory
{
    public interface IBlogRepo
    {
        public Task<Enums.StatusCode> SaveBlogAsync(
        NewsEventDTO model,
        int adminUserId,
        string? thumbnailPath = null,
        string? ogImagePath = null,
        string? twitterImagePath = null
    );
        public List<NewsEventDTO> GetNewsEventsList();
        public NewsEventDTO GetBlogById(int blogId);
        public Enums.StatusCode DeleteBlogRecord(int blogId);

    }
}

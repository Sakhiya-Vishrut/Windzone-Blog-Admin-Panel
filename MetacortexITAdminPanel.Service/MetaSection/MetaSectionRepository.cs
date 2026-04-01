using Microsoft.EntityFrameworkCore;
using MetacortexITAdminPanel.Common;
using MetacortexITAdminPanel.Common.Utility;
using MetacortexITAdminPanel.Domain;
using MetacortexITAdminPanel.Domain.DataContext;
using MetacortexITAdminPanel.Domain.DataModels;
using VinayakCorporation.Common.Utility;

namespace MetacortexITAdminPanel.Service.MetaSection
{
    public class MetaSectionRepository : IMetaSectionRepository
    {
        private readonly ApplicationDbContext _context;
        public MetaSectionRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Enums.StatusCode> AddEditMetaSectionForm(MetaDetailsDTO model)
        {
            try
            {
                if (model.PageID == null)
                    return Enums.StatusCode.BadRequest;

                // Fetch existing record for the page (if any)
                var entity = _context.SeoPageMeta
                    .FirstOrDefault(x => x.PageType == model.PageID && !x.IsDeleted);

                // =========================
                // UPDATE (exists)
                // =========================
                if (entity != null)
                {
                    entity.MetaTitle = model.MetaTitle;
                    entity.MetaDescription = model.MetaDescription;
                    entity.MetaKeywords = model.MetaKeywords;
                    entity.CanonicalUrl = model.CanonicalUrl;

                    entity.OgTitle = model.OgTitle;
                    entity.OgDescription = model.OgDescription;
                    entity.OgUrl = model.OgUrl;
                    entity.OgType = model.OgType;
                    entity.OgImagePath = model.OgImagePath;

                    entity.TwitterCardType = model.TwitterCard;
                    entity.TwitterTitle = model.TwitterTitle;
                    entity.TwitterDescription = model.TwitterDescription;
                    entity.TwitterImagePath = model.TwitterImagePath ?? entity.TwitterImagePath;
                    entity.TwitterHandle = model.TwitterSite;

                    entity.ModifiedAt = DateTime.Now;
                    entity.ModifiedBy = 1; // TODO: Logged-in user
                }
                // =========================
                // INSERT (not exists)
                // =========================
                else
                {
                    entity = new SeoPageMetum
                    {
                        PageType = model.PageID.Value,
                        MetaTitle = model.MetaTitle,
                        MetaDescription = model.MetaDescription,
                        MetaKeywords = model.MetaKeywords,
                        CanonicalUrl = model.CanonicalUrl,

                        OgTitle = model.OgTitle,
                        OgDescription = model.OgDescription,
                        OgUrl = model.OgUrl,
                        OgType = model.OgType,
                        OgImagePath = model.OgImagePath,

                        TwitterCardType = model.TwitterCard,
                        TwitterTitle = model.TwitterTitle,
                        TwitterDescription = model.TwitterDescription,
                        TwitterImagePath = model.TwitterImagePath,
                        TwitterHandle = model.TwitterSite,

                        CreatedAt = DateTime.Now,
                        CreatedBy = 1,
                        ModifiedAt = DateTime.Now,
                        ModifiedBy = 1,
                        IsDeleted = false
                    };
                    _context.SeoPageMeta.Add(entity);
                }

                if (model.OgImage != null)
                {
                    string filePath = Path.Combine(DateTime.Now.ToString("yyyy"),
                                  DateTime.Now.ToString("yyyy-MM")).Replace("\\", "/");

                    var ogImagePath = await FTPHelper.UploadFileToFTPHelper(
                        "",
                        model.OgImage.FileName,
                        "",
                        model.OgImage);

                    entity.OgImagePath = ogImagePath;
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

                    var twitterImagePath = await FTPHelper.UploadFileToFTPHelper(
                        "",
                        model.TwitterImage.FileName,
                        "",
                        model.TwitterImage);

                    entity.TwitterImagePath = twitterImagePath;
                }
                else
                {
                    // File is not uploaded, retain old value or set empty
                    entity.TwitterImagePath = entity.TwitterImagePath ?? string.Empty;
                }

                _context.SaveChanges();
                return Enums.StatusCode.Ok;
            }
            catch (Exception)
            {
                return Enums.StatusCode.ServerError;
            }
        }

        public MetaDetailsDTO GetMetaSectionDetailById(int id)
        {
            var entity = _context.SeoPageMeta
                .AsNoTracking()
                .FirstOrDefault(x => x.PageType == id && !x.IsDeleted);
            if (entity == null)
                return null;
            return new MetaDetailsDTO
            {
                SeoMetaId = entity.PageMetaId,
                PageID = entity.PageType,
                MetaTitle = entity.MetaTitle ?? "",
                MetaDescription = entity.MetaDescription ?? "",
                MetaKeywords = entity.MetaKeywords,
                CanonicalUrl = entity.CanonicalUrl,
                OgTitle = entity.OgTitle,
                OgDescription = entity.OgDescription,
                OgUrl = entity.OgUrl,
                OgType = entity.OgType ?? "",
                OgImagePath = CommonHelper.GetFullImagePath(entity.OgImagePath),
                TwitterCard = entity.TwitterCardType ?? "",
                TwitterTitle = entity.TwitterTitle,
                TwitterDescription = entity.TwitterDescription,
                TwitterImagePath = CommonHelper.GetFullImagePath(entity.TwitterImagePath),
                TwitterSite = entity.TwitterHandle
            };
        }

        public List<MetaDetailsDTO> GetMetaDetailsList()
        {
            var data = (from metaSection in _context.SeoPageMeta
                        where metaSection.IsDeleted != true
                        select new MetaDetailsDTO
                        {
                            SeoMetaId = metaSection.PageMetaId,
                            PageID = metaSection.PageType,
                            MetaTitle = metaSection.MetaTitle ?? "",
                            MetaDescription = metaSection.MetaDescription ?? "",
                            MetaKeywords = metaSection.MetaKeywords,
                            CanonicalUrl = metaSection.CanonicalUrl,
                            OgTitle = metaSection.OgTitle,
                            OgDescription = metaSection.OgDescription,
                            OgUrl = metaSection.OgUrl,
                            OgType = metaSection.OgType ?? "",
                            OgImagePath = CommonHelper.GetFullImagePath(metaSection.OgImagePath),
                            TwitterCard = metaSection.TwitterCardType ?? "",
                            TwitterTitle = metaSection.TwitterTitle,
                            TwitterDescription = metaSection.TwitterDescription,
                            TwitterImagePath = CommonHelper.GetFullImagePath(metaSection.TwitterImagePath),
                            TwitterSite = metaSection.TwitterHandle,
                            PageName = MetacortexITAdminPanel.Common.EnumExtensions.GetEnumDescription((Enums.MenuPage)metaSection.PageType),
                            ModifiedAt = metaSection.ModifiedAt
                        }).ToList();
            return data;
        }

    }
}

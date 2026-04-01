using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amazon.Runtime;
using Amazon.Runtime.Internal.Transform;
using MetacortexITAdminPanel.Common;
using MetacortexITAdminPanel.Common.Utility;
using MetacortexITAdminPanel.Domain;
using MetacortexITAdminPanel.Domain.DataContext;
using MetacortexITAdminPanel.Domain.DataModels;
using VinayakCorporation.Common.Utility;

namespace MetacortexITAdminPanel.Service.Collection
{
    public class CollectionRepository : ICollectionRepository
    {
        private readonly ApplicationDbContext _context;
        public CollectionRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public Enums.StatusCode AddEditCollectionCategory(CollectionCategoryDTO model)
        {
            try
            {
                // EDIT
                if (model.CategoryId.HasValue && model.CategoryId.Value > 0)
                {
                    var existingCategory = _context.CatCollectionCategories
                                                   .FirstOrDefault(x => x.CollectionCategoryId == model.CategoryId.Value
                                                                     && !x.IsDeleted);

                    if (existingCategory == null)
                        return Enums.StatusCode.NotFound;

                    existingCategory.CategoryName = model.CategoryName;
                    existingCategory.Description = model.CategoryDescription;
                    existingCategory.Sequence = model.Sequence;
                    existingCategory.ModifiedAt = DateTime.Now;
                    existingCategory.ModifiedBy = 1;

                    _context.SaveChanges();
                    return Enums.StatusCode.Ok;
                }

                var category = new CatCollectionCategory
                {
                    CategoryName = model.CategoryName,
                    Description = model.CategoryDescription,
                    Sequence = model.Sequence,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    CreatedBy = 1,
                    ModifiedAt = DateTime.Now,
                    ModifiedBy = 1
                };

                _context.CatCollectionCategories.Add(category);
                _context.SaveChanges();

                return Enums.StatusCode.Ok;
            }
            catch (Exception)
            {
                return Enums.StatusCode.ServerError;
            }
        }

        public List<CollectionCategoryDTO> GetCollectionCategoryList()
        {
            try
            {
                var collectionList = _context.CatCollectionCategories.Where(x => x.IsDeleted != true).Select(x => new CollectionCategoryDTO()
                {
                    CategoryName = x.CategoryName,
                    CategoryDescription = x.Description,
                    Sequence = x.Sequence,
                    CategoryId = x.CollectionCategoryId
                }).OrderBy(x => x.Sequence).ToList();
                return collectionList;
            }
            catch (Exception ex)
            {
                return new List<CollectionCategoryDTO>();
            }
        }
        public Enums.StatusCode DeleteCollectionCategory(int id)
        {
            try
            {
                var category = _context.CatCollectionCategories.FirstOrDefault(x => x.CollectionCategoryId == id);
                if (category != null)
                {
                    category.IsDeleted = true;
                    category.DeletedBy = 1;
                    category.DeletedAt = DateTime.Now;
                    category.ModifiedAt = DateTime.Now;
                    category.ModifiedBy = 1;
                    _context.Update(category);
                    _context.SaveChanges();
                    return Enums.StatusCode.Ok;
                }
                return Enums.StatusCode.NotFound;
            }
            catch (Exception ex)
            {
                return Enums.StatusCode.ServerError;
            }
        }
        public CollectionCategoryDTO? GetCollectionCategoryById(int id)
        {
            try
            {
                var category = (from categories in _context.CatCollectionCategories
                                where categories.IsDeleted != true && categories.CollectionCategoryId == id
                                select new CollectionCategoryDTO
                                {
                                    CategoryId = categories.CollectionCategoryId,
                                    CategoryDescription = categories.Description,
                                    CategoryName = categories.CategoryName,
                                    Sequence = categories.Sequence
                                }).FirstOrDefault();
                return category;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<Enums.StatusCode> AddEditCollection(CollectionDTO model)
        {
            try
            {
                ColCollection? entity;

                if (model.CollectionId == 0 || model.CollectionId == null)
                {
                    entity = new ColCollection
                    {
                        CreatedAt = DateTime.Now,
                        CreatedBy = 1,
                        IsDeleted = false
                    };

                    _context.ColCollections.Add(entity);
                }
                else
                {
                    entity = _context.ColCollections
                        .FirstOrDefault(x => x.CollectionId == model.CollectionId && !x.IsDeleted);

                    if (entity == null)
                    {
                        return Enums.StatusCode.NotFound;
                    }

                    entity.ModifiedAt = DateTime.Now;
                    entity.ModifiedBy = 1;
                }

                // Common fields
                entity.CollectionCategoryId = model.CollectionCategoryId;
                entity.ProductName = model.ProductName;
                entity.ProductDescription = model.ProductDescription;
                entity.Sequence = model.Sequence;

                entity.ProductThumbnailPath = model.ProductImageLink ?? "";
                entity.ProductThumbnailAltText = model.ProductThumbnailAlternate;

                entity.ProductCataloguePath = model.ProductImageLink ?? "";
                entity.ProductCatalogueAltText = model.ProductCatalogueAlternate;
                entity.CollectionSize = model.Size;
                // SEO
                entity.MetaTitle = model.MetaTitle;
                entity.MetaDescription = model.MetaDescription;
                entity.MetaKeywords = model.MetaKeywords;
                entity.CanonicalUrl = model.MetaUrl;

                // Social
                entity.SocialTitle = model.OgTitle;
                entity.SocialDescription = model.OgDescription;
                entity.SocialImagePath = model.ProductImageLink ?? "";
                entity.TwitterCardType = model.TwitterCard;

                if (model.ProductImage != null)
                {
                    string filePath = Path.Combine(DateTime.Now.ToString("yyyy"),
                                  DateTime.Now.ToString("yyyy-MM")).Replace("\\", "/");

                    var productImagePath = await FTPHelper.UploadFileToFTPHelper(
                        "",
                        model.ProductImage.FileName,
                        "",
                        model.ProductImage);

                    entity.ProductThumbnailPath = productImagePath;
                }
                else
                {
                    // File is not uploaded, retain old value or set empty
                    entity.ProductThumbnailPath = model.ProductImageLink;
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

                    entity.SocialImagePath = ogImagePath;
                }
                else
                {
                    // File is not uploaded, retain old value or set empty
                    entity.SocialImagePath = model.OgImageLink;
                }

                if (model.ProductCatalogue != null)
                {
                    string filePath = Path.Combine(DateTime.Now.ToString("yyyy"),
                                  DateTime.Now.ToString("yyyy-MM")).Replace("\\", "/");

                    var productCatalogueFilePath = await FTPHelper.UploadFileToFTPHelper(
                        "",
                        model.ProductCatalogue.FileName,
                        "",
                        model.ProductCatalogue);

                    entity.ProductCataloguePath = productCatalogueFilePath;
                }
                else
                {
                    entity.ProductCataloguePath = model.ProductCatalogueLink;
                }
                _context.SaveChanges();
                return Enums.StatusCode.Ok;
            }
            catch (Exception ex)
            {
                return Enums.StatusCode.ServerError;
            }
        }
        public List<CollectionDTO> GetCollectionList()
        {
            try
            {
                var collectionList = (from collection in _context.ColCollections
                                      join category in _context.CatCollectionCategories
                                      on collection.CollectionCategoryId equals category.CollectionCategoryId
                                      where collection.IsDeleted != true
                                      orderby collection.Sequence ascending, collection.ModifiedAt descending
                                      select new CollectionDTO()
                                      {
                                          CollectionId = collection.CollectionId,
                                          ProductName = collection.ProductName ?? "",
                                          ProductDescription = collection.ProductDescription ?? "",
                                          Sequence = collection.Sequence,
                                          ProductImageLink = collection.ProductThumbnailPath,
                                          ProductCatalogueLink = collection.ProductCataloguePath,
                                          MetaTitle = collection.MetaTitle,
                                          MetaDescription = collection.MetaDescription,
                                          MetaKeywords = collection.MetaKeywords,
                                          MetaUrl = collection.CanonicalUrl,
                                          OgTitle = collection.SocialTitle,
                                          OgDescription = collection.SocialDescription,
                                          OgImageLink = collection.SocialImagePath,
                                          TwitterCard = collection.TwitterCardType ?? "",
                                          CollectionCategoryName = category.CategoryName,
                                          Size = collection.CollectionSize
                                      }).OrderBy(x => x.Sequence).ToList();

                return collectionList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public CollectionDTO GetCollectionById(int id)
        {
            try
            {
                var collectionRecord = (from collection in _context.ColCollections
                                        join category in _context.CatCollectionCategories
                                        on collection.CollectionCategoryId equals category.CollectionCategoryId
                                        where collection.IsDeleted != true && collection.CollectionId == id
                                        select new CollectionDTO()
                                        {
                                            CollectionId = collection.CollectionId,
                                            ProductName = collection.ProductName ?? " ",
                                            ProductDescription = collection.ProductDescription ?? "",
                                            Sequence = collection.Sequence,
                                            ProductImageLink =collection.ProductThumbnailPath,
                                            ProductCatalogueLink = collection.ProductCataloguePath,
                                            MetaTitle = collection.MetaTitle,
                                            MetaDescription = collection.MetaDescription,
                                            MetaKeywords = collection.MetaKeywords,
                                            MetaUrl = collection.CanonicalUrl,
                                            OgTitle = collection.SocialTitle,
                                            OgDescription = collection.SocialDescription,
                                            OgImageLink = collection.SocialImagePath,
                                            TwitterCard = collection.TwitterCardType ?? "",
                                            CollectionCategoryName = category.CategoryName,
                                            CollectionCategoryId = category.CollectionCategoryId,
                                            ProductCatalogueAlternate = collection.ProductCatalogueAltText,
                                            ProductThumbnailAlternate = collection.ProductThumbnailAltText,
                                            Size = collection.CollectionSize
                                        }).OrderBy(x => x.Sequence).FirstOrDefault();
                return collectionRecord;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public Enums.StatusCode DeleteCollection(int id)
        {
            try
            {
                var collection = _context.ColCollections.FirstOrDefault(x => x.CollectionId == id);
                if (collection != null)
                {
                    collection.IsDeleted = true;
                    collection.DeletedBy = 1;
                    collection.DeletedAt = DateTime.Now;
                    collection.ModifiedAt = DateTime.Now;
                    collection.ModifiedBy = 1;
                    _context.Update(collection);
                    _context.SaveChanges();
                    return Enums.StatusCode.Ok;
                }
                return Enums.StatusCode.NotFound;
            }
            catch (Exception ex)
            {
                return Enums.StatusCode.ServerError;
            }
        }
    }
}

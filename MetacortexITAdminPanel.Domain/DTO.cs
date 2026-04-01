using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using MetacortexITAdminPanel.Domain.DataModels;
using static MetacortexITAdminPanel.Common.Enums;

namespace MetacortexITAdminPanel.Domain
{
    public class CollectionCategoryDTO
    {
        public string CategoryName { get; set; }
        public string CategoryDescription { get; set; }
        public int Sequence { get; set; }
        public int? CategoryId { get; set; }
    }

    public class NewsEventDTO
    {

        public int? BlogId { get; set; }

        [Required]
        [MaxLength(115)]
        public string BlogTitle { get; set; }

        [Required]
        public string BlogContent { get; set; }

        public IFormFile? Thumbnail { get; set; }

        [Required]
        [MaxLength(115)]
        public string ThumbnailAltText { get; set; }

        [MaxLength(115)]
        public string? MetaTitle { get; set; }

        [MaxLength(300)]
        public string? MetaDescription { get; set; }

        public string? MetaKeywords { get; set; }

        [Required]
        public string MetaUrl { get; set; }

        public string? CanonicalUrl { get; set; }

        public string? OgTitle { get; set; }

        public string? OgDescription { get; set; }

        public IFormFile? OgImage { get; set; }

        public string TwitterCard { get; set; } = "summary";

        public string? TwitterTitle { get; set; }

        public string? TwitterDescription { get; set; }

        public IFormFile? TwitterImage { get; set; }

        public bool IsActive { get; set; } = true;
        public string? ThumbnailLink { get; set; }
        public string? OgImageLink { get; set; }
        public string? TwitterImageLink { get; set; }
    }

    public class SliderDTO
    {
        public int? SliderId { get; set; }
        public IFormFile? Thumbnail { get; set; }
        public string? ThumbnailLink { get; set; }
        public string AltText { get; set; }
        public decimal Sequence { get; set; }
    }
    public class CollectionDTO
    {
        public int? CollectionId { get; set; }
        public List<CollectionCategoryDTO> CollectionCategoryDropdown { get; set; }
        public int CollectionCategoryId { get; set; }
        public string? CollectionCategoryName { get; set; }
        public string ProductName { get; set; }
        public string Size { get; set; }
        public IFormFile? ProductImage { get; set; }
        public string? ProductImageLink { get; set; }
        public string? ProductThumbnailAlternate { get; set; }
        public IFormFile? ProductCatalogue { get; set; }
        public string? ProductCatalogueLink { get; set; }
        public string? ProductCatalogueAlternate { get; set; }
        public string ProductDescription { get; set; }
        public decimal Sequence { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaKeywords { get; set; }
        public string? MetaUrl { get; set; }
        public string? OgTitle { get; set; }
        public string? OgDescription { get; set; }
        public IFormFile? OgImage { get; set; }
        public string? OgImageLink { get; set; }
        public string TwitterCard { get; set; } = "summary";
    }
    public class MetaDetailsDTO
    {
        public int? PageID { get; set; }
        public string? PageName { get; set; }
        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }
        public string? MetaKeywords { get; set; }
        public string? CanonicalUrl { get; set; }
        public string? OgTitle { get; set; }
        public string? OgDescription { get; set; }
        public string? OgUrl { get; set; }
        public string OgType { get; set; } = "website";
        public IFormFile? OgImage { get; set; }
        public string? OgImagePath { get; set; }
        public string TwitterCard { get; set; } = "summary";
        public string? TwitterTitle { get; set; }
        public string? TwitterDescription { get; set; }
        public IFormFile? TwitterImage { get; set; }
        public string? TwitterImagePath { get; set; }
        public string? TwitterSite { get; set; }
        public int SeoMetaId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}
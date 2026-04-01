using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MetacortexITAdminPanel.Common;
using MetacortexITAdminPanel.Domain;

namespace MetacortexITAdminPanel.Service.Collection
{
    public interface ICollectionRepository
    {
        public Enums.StatusCode AddEditCollectionCategory(CollectionCategoryDTO model);
        public List<CollectionCategoryDTO> GetCollectionCategoryList();
        public Enums.StatusCode DeleteCollectionCategory(int id);
        public CollectionCategoryDTO? GetCollectionCategoryById(int id);
        public List<CollectionDTO> GetCollectionList();
        public Task<Enums.StatusCode> AddEditCollection(CollectionDTO model);
        public CollectionDTO GetCollectionById(int id);
        public Enums.StatusCode DeleteCollection(int id);

    }
}

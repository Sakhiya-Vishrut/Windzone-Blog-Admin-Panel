using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MetacortexITAdminPanel.Common;
using MetacortexITAdminPanel.Domain;

namespace MetacortexITAdminPanel.Service.MetaSection
{
    public interface IMetaSectionRepository
    {
        public Task<Enums.StatusCode> AddEditMetaSectionForm(MetaDetailsDTO model);
        public MetaDetailsDTO GetMetaSectionDetailById(int id);
        public List<MetaDetailsDTO> GetMetaDetailsList();

    }
}

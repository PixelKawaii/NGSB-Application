using NGSB.Models.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace NGSB.Models.Maps
{
    public class Tbl_roles_Map : EntityTypeConfiguration<Tbl_roles_Model>
    {
        public Tbl_roles_Map()
        {
            HasKey(x => x.id);
            ToTable("tbl_roles");

        }
    }
}

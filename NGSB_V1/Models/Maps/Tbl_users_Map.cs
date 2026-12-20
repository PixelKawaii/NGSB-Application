using NGSB.Models.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace NGSB.Models.Maps
{
    public class Tbl_users_Map : EntityTypeConfiguration<Tbl_users_Model>
    {
        public Tbl_users_Map()
        {
            HasKey(x => x.id);
            ToTable("tbl_users");

        }
    }
}
using NGSB.Models.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace NGSB.Models.Maps
{
    public class Tbl_account_category_Maps : EntityTypeConfiguration<Tbl_account_category_Model>
    {
        public Tbl_account_category_Maps()
        {
            HasKey(x => x.id);
            ToTable("tbl_account_categories");

        }
    }
}
using NGSB.Models.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace NGSB.Models.Maps
{
    public class Tbl_user_account_Maps : EntityTypeConfiguration<Tbl_user_accounts_Model>
    {
        public Tbl_user_account_Maps()
        {
            HasKey(x => x.id);
            ToTable("tbl_user_accounts");

        }
    }
}
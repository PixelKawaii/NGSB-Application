using NGSB.Models.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace NGSB.Models.Maps
{
    public class Tbl_transaction_Maps : EntityTypeConfiguration<Tbl_transaction_Model>
    {
        public Tbl_transaction_Maps()
        {
            HasKey(x => x.id);
            ToTable("tbl_transactions");

        }
    }
}
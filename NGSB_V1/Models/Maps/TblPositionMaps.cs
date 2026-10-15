using NGSB.Models.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace NGSB.Models.Maps
{
    public class TblPositionMaps : EntityTypeConfiguration<TblPositionModel>
    {
        public TblPositionMaps()
        {
            HasKey(x => x.postID);
            ToTable("tblposition");
        }
    }
}
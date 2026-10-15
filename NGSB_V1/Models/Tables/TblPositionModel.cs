using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models.Tables
{
    public class TblPositionModel
    {
        public int postID { get; set; }
        public string postDescription { get; set; }
        public DateTime createAt { get; set; }
        public DateTime updateAt { get; set; }
    }
}
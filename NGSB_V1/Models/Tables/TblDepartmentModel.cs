using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models.Tables
{
    public class TblDepartmentModel
    {
        public int deptID { get; set; }
        public string deptDescription { get; set; }
        public DateTime createAt { get; set; }
        public DateTime updateAt { get; set; }
    }
}
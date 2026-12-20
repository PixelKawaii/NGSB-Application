using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models.Tables
{
    public class Tbl_roles_Model
    {
        public int id { get; set; }
        public string role_name { get; set; } // 'admin' or 'user'
        public string description { get; set; }
        public DateTime created_at { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models.Tables
{
    public class Tbl_users_Model
    {

        public int id {  get; set; }
        public int role_id { get; set; } // FK -> tbl_roles.id (1 = admin, 2 = user)
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string email { get; set; }
        public string contact { get; set; } // 11-digit PH mobile (e.g. 09171234567)
        public string password { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }

    }
}
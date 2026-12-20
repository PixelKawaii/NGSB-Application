using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models.Tables
{
    public class Tbl_banks_Model
    {
        public int id { get; set; }
        public int category_id { get; set; }       // FK -> tbl_account_categories.id
        public string bank_name { get; set; }      // 'Maya', 'GCash', 'BDO Unibank'
        public string theme_gradient { get; set; } // 'g-maya', 'g-gcash', 'g-bdo'
        public DateTime created_at { get; set; }
    }
}

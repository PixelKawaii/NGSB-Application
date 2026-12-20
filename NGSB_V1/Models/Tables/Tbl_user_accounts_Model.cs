using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models.Tables
{
    public class Tbl_user_accounts_Model
    {

        public int id {  get; set; }
        public int user_id { get; set; }
        public int bank_id { get; set; } // FK -> tbl_banks.id (bank name, gradient & category live there now)
        public string account_number { get; set; }
        public decimal balance { get; set; }
        public string currency { get; set; }
        public string note { get; set; }
        public bool is_active { get; set; } // TINYINT(1) -> bool
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }

    }
}
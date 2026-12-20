using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models.Tables
{
    public class Tbl_transaction_Model
    {
        public int id { get; set; }
        public int account_id { get; set; }
        public int transaction_type_id { get; set; } // FK -> tbl_transaction_types.id
        public decimal amount { get; set; }
        public string description { get; set; }
        public string reference_number { get; set; }
        public DateTime transaction_date {  get; set; }
    }
}
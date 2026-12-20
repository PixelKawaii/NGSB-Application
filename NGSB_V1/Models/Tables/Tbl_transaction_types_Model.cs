using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models.Tables
{
    public class Tbl_transaction_types_Model
    {
        public int id { get; set; }
        public string type_name { get; set; } // 'Deposit', 'Withdrawal', 'Transfer'
        public DateTime created_at { get; set; }
    }
}

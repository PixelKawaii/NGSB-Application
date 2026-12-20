using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models.Tables
{
    public class Tbl_account_category_Model
    {
        public int id {  get; set; }
        public string category_name { get; set; } // If E-Wallet, Online Bank or Tradtional Bank
        public DateTime created_at { get; set; }
    }
}
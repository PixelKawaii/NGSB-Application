using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models
{
    public class CardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalAccounts { get; set; }
        public int AccountsWithQr { get; set; }
        public double StorageUsedKB { get; set; }
        public double StorageUsedMB { get; set; }
        public double StorageFreePercent { get; set; }
    }
}
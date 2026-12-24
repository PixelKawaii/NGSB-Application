using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models.Firestore
{
    [FirestoreData]
    public class FirestoreBalanceLogModel
    {
        [FirestoreDocumentId]
        public string Id { get; set; }

        [FirestoreProperty("accountId")]
        public string AccountId { get; set; }

        [FirestoreProperty("bankName")]
        public string BankName { get; set; }

        [FirestoreProperty("previousBalance")]
        public double PreviousBalance { get; set; }

        [FirestoreProperty("newBalance")]
        public double NewBalance { get; set; }

        [FirestoreProperty("delta")]
        public double Delta { get; set; }

        [FirestoreProperty("note")]
        public string Note { get; set; }

        [FirestoreProperty("timestamp")]
        public Timestamp Timestamp { get; set; }
    }
}
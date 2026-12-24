using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Google.Cloud.Firestore;

namespace NGSB.Models.Firestore
{
    [FirestoreData]
    public class FirestoreContactChannelModel
    {
        [FirestoreDocumentId]
        public string Id { get; set; }

        [FirestoreProperty("bankName")]
        public string BankName { get; set; }

        [FirestoreProperty("type")]
        public string Type { get; set; }

        [FirestoreProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [FirestoreProperty("accountName")]
        public string AccountName { get; set; }

        [FirestoreProperty("hasQr")]
        public bool HasQr { get; set; }

        [FirestoreProperty("createdAt")]
        public Timestamp? CreatedAt { get; set; }

        [FirestoreProperty("updatedAt")]
        public Timestamp? UpdatedAt { get; set; }

    }
}
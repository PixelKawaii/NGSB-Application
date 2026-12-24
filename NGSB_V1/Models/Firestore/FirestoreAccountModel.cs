using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGSB.Models.Firestore
{
    [FirestoreData]
    public class FirestoreAccountModel
    {
        [FirestoreDocumentId]
        public string Id { get; set; }

        [FirestoreProperty("bankName")]
        public string BankName { get; set; }

        [FirestoreProperty("label")]
        public string Label {  get; set; }

        [FirestoreProperty("type")]
        public string Type { get; set; }

        [FirestoreProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [FirestoreProperty("balance")]
        public double Balance { get; set; }

        [FirestoreProperty("cardColor")]
        public string CardColor { get; set; }

        [FirestoreProperty("hasQr")]
        public bool HasQr {  get; set; }

        [FirestoreProperty("isPinned")]
        public bool IsPinned { get; set; }

        [FirestoreProperty("createdAt")]
        public Timestamp? CreatedAt { get; set; }

        [FirestoreProperty("updatedAt")]
        public Timestamp UpdatedAt { get; set; }


    }
}
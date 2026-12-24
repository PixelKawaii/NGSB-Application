using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Google.Cloud.Firestore;
using System.Collections.Generic;


namespace NGSB.Models.Firestore
{
    [FirestoreData]
    public class FirestoreContactModel
    {
        [FirestoreDocumentId]
        public string Id { get; set; }
        [FirestoreProperty("name")]
        public string Name { get; set; }

        [FirestoreProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [FirestoreProperty("isFavorite")]
        public bool IsFavorite { get; set; }

        [FirestoreProperty("banksSummary")]
        public List<string> BanksSummary { get; set; }

        [FirestoreProperty("createdAt")]
        public Timestamp CreatedAt { get; set; }

        [FirestoreProperty("updatedAt")]
        public Timestamp? UpdatedAt { get; set; }


    }
}
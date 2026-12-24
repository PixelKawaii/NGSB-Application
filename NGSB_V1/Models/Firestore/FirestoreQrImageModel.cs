using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Google.Cloud.Firestore;

namespace NGSB.Models.Firestore
{
    [FirestoreData]
    public class FirestoreQrImageModel
    {
        [FirestoreDocumentId]
        public string Id { get; set; }

        [FirestoreProperty("ownerType")]
        public string OwnerType { get; set; }

        [FirestoreProperty("qrBase64")]
        public string QrBase64 { get; set; }

        [FirestoreProperty("updatedAt")]
        public Timestamp UpdateAt { get; set; }
    }
}
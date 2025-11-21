using System.Collections.Generic;
using System.Linq;

namespace Contract_Claims_Systems.POE.Models
{
    public static class DataService
    {
        private static List<Claim> _claims = new List<Claim>();
        private static List<Document> _documents = new List<Document>();
        private static int _claimCounter = 1;
        private static int _documentCounter = 1;

        // CLAIM METHODS
        public static void AddClaim(Claim claim)
        {
            claim.ClaimId = $"CLM-{System.DateTime.Now:yyyyMMdd}-{_claimCounter++}";
            claim.SubmissionDate = System.DateTime.Now;
            claim.Status = "Pending"; // Default to Pending for Coordinator review
            _claims.Add(claim);
        }

        public static List<Claim> GetAllClaims()
        {
            return _claims;
        }

        public static Claim GetClaimById(string claimId)
        {
            return _claims.FirstOrDefault(c => c.ClaimId == claimId);
        }

        public static void UpdateClaimStatus(string claimId, string status, string approvedBy = null, string rejectionReason = null)
        {
            var claim = _claims.FirstOrDefault(c => c.ClaimId == claimId);
            if (claim != null)
            {
                claim.Status = status;
                if (status == "Approved")
                {
                    claim.ApprovedBy = approvedBy;
                    claim.ApprovalDate = System.DateTime.Now;
                }
                else if (status == "Rejected")
                {
                    claim.RejectionReason = rejectionReason;
                    claim.ApprovalDate = System.DateTime.Now;
                }
            }
        }

        // DOCUMENT METHODS
        public static void AddDocument(Document document)
        {
            document.DocumentId = $"DOC-{System.DateTime.Now:yyyyMMdd}-{_documentCounter++}";
            document.UploadDate = System.DateTime.Now;
            _documents.Add(document);
        }

        public static List<Document> GetAllDocuments()
        {
            return _documents;
        }

        public static List<Claim> GetClaimsForDocuments()
        {
            return _claims;
        }
    }
}
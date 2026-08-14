using System;

namespace StartupFunding.Application.Validators
{
    public class ProposalValidator
    {
        public static bool ValidateProposalSubmission(
            string startupName,
            string title,
            decimal requestedAmount,
            decimal equityOffered,
            out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(startupName) || startupName.Trim().Length < 2)
            {
                errorMessage = "Startup Name is required and must be at least 2 characters long.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(title) || title.Trim().Length < 5)
            {
                errorMessage = "Proposal Title is required and must be at least 5 characters long.";
                return false;
            }

            if (requestedAmount <= 0)
            {
                errorMessage = "Requested Funding Amount must be greater than zero.";
                return false;
            }

            if (equityOffered < 0 || equityOffered > 100)
            {
                errorMessage = "Equity Offered must be between 0% and 100%.";
                return false;
            }

            return true;
        }
    }
}

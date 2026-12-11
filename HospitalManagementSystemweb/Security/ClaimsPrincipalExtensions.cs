using System.Globalization;
using System.Security.Claims;

namespace HospitalManagementSystemweb.Security
{
    // SC-A01: helper for ownership checks (for Member B).
    //
    // IMPORTANT: ClaimTypes.NameIdentifier is the Identity user ID (AspNetUsers.Id, a GUID
    // string), NOT the patient ID. Appointments and other patient data are keyed by
    // patients.Id, so ownership checks must compare against User.GetPatientId().
    public static class ClaimsPrincipalExtensions
    {
        // Returns the patients.Id linked to the signed-in account, or null when the account
        // has no patient record (for example an administrator) or the user is not signed in.
        public static int? GetPatientId(this ClaimsPrincipal user)
        {
            var value = user?.FindFirst(AppClaims.PatientId)?.Value;
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
                ? id
                : null;
        }
    }
}

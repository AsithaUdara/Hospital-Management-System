namespace HospitalManagementSystemweb.Security
{
    // SC-A01: custom claim types issued at sign-in.
    public static class AppClaims
    {
        // The patients.Id linked to the signed-in account (ApplicationUser.PatientId).
        // Only present for accounts linked to a patient record; never for the admin.
        public const string PatientId = "patient_id";

        // SC-A02 (POL-AUTH-10): stored in AspNetUserClaims for an account whose password was set
        // by someone else (the seeded admin). The user must change it before using the app.
        // Removed after a successful password change.
        public const string MustChangePassword = "must_change_password";

        // SC-A04: sign-in time (Unix seconds) carried in the session cookie, used to enforce
        // the absolute session lifetime (AbsoluteSessionLimit). Never stored in the database.
        public const string AuthTime = "auth_time";
    }
}

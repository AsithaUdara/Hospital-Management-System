namespace HospitalManagementSystemweb.Security
{
    // SC-A01: custom claim types issued at sign-in.
    public static class AppClaims
    {
        // The patients.Id linked to the signed-in account (ApplicationUser.PatientId).
        // Only present for accounts linked to a patient record; never for the admin.
        public const string PatientId = "patient_id";
    }
}

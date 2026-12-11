namespace HospitalManagementSystemweb.Security
{
    // SC-A01: role names used across the app (seeding, registration, role checks).
    // Policy B.2 defines four roles. Self-registration only ever grants Patient;
    // there is no self-service way to obtain Admin, Doctor or Receptionist.
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Doctor = "Doctor";
        public const string Receptionist = "Receptionist";
        public const string Patient = "Patient";

        // All roles the seeder makes sure exist.
        public static readonly string[] All = { Admin, Doctor, Receptionist, Patient };

        // SC-A03: staff roles. Every account in one of these must use authenticator sign-in.
        public static readonly string[] Staff = { Admin, Doctor, Receptionist };
    }
}

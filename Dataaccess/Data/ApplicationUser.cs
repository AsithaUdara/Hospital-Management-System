using HospitalManagementSystemweb.Models;
using Microsoft.AspNetCore.Identity;

namespace HospitalManagementSystemweb.Dataaccess.Data
{
    // SC-A01: application user for ASP.NET Core Identity.
    // PatientId optionally links a sign-in account to a row in the patients table,
    // so bookings can later be bound to the signed-in patient (Member B).
    public class ApplicationUser : IdentityUser
    {
        public int? PatientId { get; set; }

        public Patient? Patient { get; set; }
    }
}

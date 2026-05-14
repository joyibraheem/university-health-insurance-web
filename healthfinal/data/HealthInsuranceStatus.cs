
namespace UniversityHealthInsurance.Models
{
    public class HealthInsuranceStatus
    {
        public string Status { get; private set; }

        private HealthInsuranceStatus(string status)
        {
            Status = status;
        }

        public static explicit operator HealthInsuranceStatus(string status)
        {
            if (status == "Active" || status == "Inactive")
            {
                return new HealthInsuranceStatus(status);
            }
            throw new System.InvalidCastException("القيمة غير صالحة. يجب أن تكون 'Active' أو 'Inactive'.");
        }
    }
}
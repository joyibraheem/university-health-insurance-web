using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel;

namespace UniversityHealthInsurance.Models
{
    public class Certificate
    {
        [Key]
        public int CertificateID { get; set; }

        [Required]
        [StringLength(100)]
        [DisplayName("Name")]
        public string Name { get; set; }

        [StringLength(100)]
        public string Specialization { get; set; }

        [Required]
        [StringLength(50)]
        [DisplayName("License Number")]
        public string LicenseNumber { get; set; }
        [Required]
        public int UserID { get; set; }
        public UserModel? User { get; set; }

    }
}
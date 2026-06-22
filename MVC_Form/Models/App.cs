using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Form.Models
{
    public class App
    {
        [Key]
        public string? Applicant_Id { get; set; }

        public string? Applicant_FullName { get; set; }
        [NotMapped]
        public string? FirstName { get; set; }

        [NotMapped]
        public string? MiddleName { get; set; }

        [NotMapped]
        public string? LastName { get; set; }
        public DateTime Applicant_Date_Of_Birth { get; set; }
        public int Applicant_Age { get; set; }
        public string? Applicant_Gender { get; set; }
        public string? Applicant_Skills { get; set; }
        public string? Applicant_Qualification { get; set; }
        [NotMapped]
        public string? Domain { get; set; }
        public string? Applicant_favourite_color { get; set; }
        public string? Applicant_Address { get; set; }
        [NotMapped]
        public string? City { get; set; }
        [NotMapped]
        public string? State { get; set; }
        [NotMapped]
        public string? Country { get; set; }
        [NotMapped]
        public string? Pincode { get; set; }
        public string? Applicant_Phone_Number { get; set; }
        [NotMapped]
        public string? Countrycode { get; set; }
        [Required(ErrorMessage = "Email is required")]

        [EmailAddress(ErrorMessage = "Enter valid email address")]

        [RegularExpression(
        @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        ErrorMessage = "Invalid email format")]
        public string? Applicant_Email { get; set; }

        public string? Applicant_PhotoPath { get; set; }

        public string? Applicant_ResumePath { get; set; }

        public string? Applicant_VideoPath { get; set; }

        public string? Applicant_AudioPath { get; set; }

        [NotMapped]
        public IFormFile? Applicant_Photo { get; set; }

        [NotMapped]
        public IFormFile? Applicant_Resume { get; set; }
        
        [NotMapped]
        public IFormFile? Applicant_Sample_Video { get; set; }

        [NotMapped]
        public IFormFile? Applicant_Sample_Audio { get; set; }

    }
}

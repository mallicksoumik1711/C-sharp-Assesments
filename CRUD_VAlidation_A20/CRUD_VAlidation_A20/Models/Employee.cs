using System.ComponentModel.DataAnnotations;

namespace CRUD_VAlidation_A20.Models
{
    public class Employee
    {
        [Required(ErrorMessage = "ID is required")]
        public int Id {  get; set; }

        [Required(ErrorMessage = "Name is required")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name can only contain alphabets and spaces")]
        [MinLength(15, ErrorMessage = "Name must be atleast 15 characters long")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        [CustomValidation(typeof(Employee), nameof(IsDOB))]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "Date of Joining is required")]
        [CustomValidation(typeof(Employee), nameof(IsDOJ))]
        public DateTime DOJ { get; set; }

        [Range(12000, 60000, ErrorMessage = "Salary must be between 12000 and 60000")]
        public double Salary { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [RegularExpression("^(HR|Accts|IT)$", ErrorMessage = "Dept must be HR, Accounts or IT only")]
        public string Dept { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password is required")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string confirmPassword { get; set; }


        public static ValidationResult IsDOB(object value, ValidationContext context)
        {
            if(value is DateTime date)
            {
                if(date.Year >= 2002 && date.Year <= 2005)
                {
                    return ValidationResult.Success;
                }
                return new ValidationResult("Year must be between 2002 and 2005");
            }
            return new ValidationResult("Invalid Date Of Birth");
        }

        public static ValidationResult IsDOJ(object value, ValidationContext context)
        {
            if (value is DateTime date)
            {
                if (date <= DateTime.Now)
                {
                    return ValidationResult.Success;
                }
                return new ValidationResult("Date of joining must be less than curr date");
            }
            return new ValidationResult("Invalid Date Of Joining");
        }
    }
}

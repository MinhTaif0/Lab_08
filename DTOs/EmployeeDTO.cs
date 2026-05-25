using System.ComponentModel.DataAnnotations;

namespace Lab_08.DTOs
{
    public class EmployeeDTO
    {
        [Required(ErrorMessage = "Họ tên không được để trống")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Lương phải lớn hơn 0")]
        public double Salary { get; set; }
    }
}

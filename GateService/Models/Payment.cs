using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GateService.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int AppointmentId { get; set; }

        [ForeignKey("AppointmentId")]
        public Appointment? Appointment { get; set; }

        [Required(ErrorMessage = "Введите сумму")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Сумма должна быть больше 0")]
        [DataType(DataType.Currency)]
        [Display(Name = "Сумма (BYN)")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Display(Name = "Номер чека")]
        public string ReceiptNumber { get; set; }

        [Display(Name = "Статус оплаты")]
        public string Status { get; set; } = "Оплачено";
    }
}

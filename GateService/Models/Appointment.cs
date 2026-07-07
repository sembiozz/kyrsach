using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GateService.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public int ServiceId { get; set; }

        [ForeignKey("ServiceId")]
        public Service? Service { get; set; }

        [Required(ErrorMessage = "Выберите дату")]
        [Display(Name = "Дата записи")]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        [Display(Name = "Статус")]
        public string Status { get; set; } = "Подтверждено";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

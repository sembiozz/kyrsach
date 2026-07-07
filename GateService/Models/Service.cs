using System.ComponentModel.DataAnnotations;

namespace GateService.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название услуги")]
        [Display(Name = "Название услуги")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Введите описание")]
        [Display(Name = "Описание")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Введите стоимость")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Стоимость должна быть больше 0")]
        [DataType(DataType.Currency)]
        [Display(Name = "Стоимость (BYN)")]
        public decimal Price { get; set; }

        [Display(Name = "Изображение")]
        public string? ImageUrl { get; set; }
    }
}

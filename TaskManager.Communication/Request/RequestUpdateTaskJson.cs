using System.ComponentModel.DataAnnotations;
using TaskManager.Communication.Enums;

namespace TaskManager.Communication.Request;
public class RequestUpdateTaskJson
{
    [Required(ErrorMessage = "Nome é obrigátório")]
    [MaxLength(100, ErrorMessage = "Nome deve ter até 100 caracteres")]
    public string Name { get; set; } = string.Empty;
    [MaxLength(500, ErrorMessage = "Descrição deve ter até 500 caracteres")]
    public string? Description { get; set; } = string.Empty;
    public Priority Priority { get; set; } = Priority.Low;
    public Status Status { get; set; } = Status.Pending;
    public DateTime DueDate { get; set; }
}

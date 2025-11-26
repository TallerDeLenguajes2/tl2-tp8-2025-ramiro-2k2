using System.ComponentModel.DataAnnotations;
namespace SistemaPresupuestos.Web.ViewModels;


public class LoginViewModel
{
    [Required] 
    [Display(Name = "Usuario")] 
    public string Username { get; set; }

    [Required]
    [Display(Name = "Contraseña")]
    [DataType(DataType.Password)] 
    public string Password { get; set; }
    public string? ErrorMessage { get; set; }
}
using FluentValidation;
using BoticaOnlineAPI.DTOs;

namespace BoticaOnlineAPI.Validators
{
    public class CrearProductoDtoValidator : AbstractValidator<CrearProductoDto>
    {
        public CrearProductoDtoValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty().WithMessage("Nombre requerido");
            RuleFor(x => x.Precio).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
        }
    }
}

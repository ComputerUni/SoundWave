using FluentValidation;
using SoundWave.DTO.PlaylistDtos;

namespace SoundWave.Business.ValidationRules.PlaylistValidation
{
    public class CreatePlaylistValidator : AbstractValidator<CreatePlaylistDto>
    {
        public CreatePlaylistValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Çalma listesi adı boş bırakılamaz.")
                .MinimumLength(2).WithMessage("Çalma listesi adı en az 2 karakter olmalıdır.")
                .MaximumLength(100).WithMessage("Çalma listesi adı en fazla 100 karakter olmalıdır.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Description));

            RuleFor(x => x.CoverImageUrl)
                .NotEmpty().WithMessage("Çalma listesinin kapak görsel yolu boş geçilemez")
                .When(x => !string.IsNullOrEmpty(x.CoverImageUrl));


        }
    }
}

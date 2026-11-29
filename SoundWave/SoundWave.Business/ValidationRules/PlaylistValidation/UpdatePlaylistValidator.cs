using FluentValidation;
using SoundWave.DTO.PlaylistDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SoundWave.Business.ValidationRules.PlaylistValidation
{
    public class UpdatePlaylistValidator : AbstractValidator<UpdatePlaylistDto>
    {
        public UpdatePlaylistValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz çalma listesi bilgisi.");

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

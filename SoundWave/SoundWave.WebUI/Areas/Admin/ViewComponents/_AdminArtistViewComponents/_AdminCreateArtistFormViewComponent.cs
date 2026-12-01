using Microsoft.AspNetCore.Mvc;
using SoundWave.DTO.ArtistDtos;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents._AdminArtistViewComponents
{
    public class _AdminCreateArtistFormViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(CreateArtistDto dto)
        {
            return View(dto);
        }
    }
}

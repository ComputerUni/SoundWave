using Microsoft.AspNetCore.Mvc;
using SoundWave.DTO.ArtistDtos;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents._AdminArtistViewComponents
{
    public class _AdminUpdateArtistHeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(UpdateArtistDto dto)
        {
            return View(dto);
        }
    }
}

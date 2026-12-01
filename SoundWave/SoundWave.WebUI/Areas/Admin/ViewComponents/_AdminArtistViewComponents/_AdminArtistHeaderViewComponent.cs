using Microsoft.AspNetCore.Mvc;
using SoundWave.DTO.ArtistDtos;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents._AdminArtistViewComponents
{
    public class _AdminArtistHeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(List<ResultArtistDto> artists)
        {
            return View(artists);
        }
    }
}

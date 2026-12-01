using Microsoft.AspNetCore.Mvc;
using SoundWave.DTO.SongDtos;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents._AdminSongViewComponents
{
    public class _AdminCreateSongFormViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(CreateSongDto dto)
        {
            return View(dto);
        }
    }
}

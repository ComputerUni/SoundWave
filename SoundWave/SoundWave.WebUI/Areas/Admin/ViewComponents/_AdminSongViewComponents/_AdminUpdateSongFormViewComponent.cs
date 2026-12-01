using Microsoft.AspNetCore.Mvc;
using SoundWave.DTO.SongDtos;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents._AdminSongViewComponents
{
    public class _AdminUpdateSongFormViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(UpdateSongDto dto)
        {
            return View(dto);
        }
    }
}

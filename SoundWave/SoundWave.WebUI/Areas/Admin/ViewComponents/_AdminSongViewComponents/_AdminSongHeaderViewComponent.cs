using Microsoft.AspNetCore.Mvc;
using SoundWave.DTO.SongDtos;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents._AdminSongViewComponents
{
    public class _AdminSongHeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(List<ResultSongDto> dto)
        {
            return View(dto);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using SoundWave.DTO.SongDtos;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents._AdminSongViewComponents
{
    public class _AdminSongTableViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(List<ResultSongDto> dto)
        {
            return View(dto);
        }
    }
}

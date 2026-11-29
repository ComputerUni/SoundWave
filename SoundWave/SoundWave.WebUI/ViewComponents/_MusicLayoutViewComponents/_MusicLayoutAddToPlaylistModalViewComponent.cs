using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Business.Services.Abstract;
using SoundWave.DTO.PlaylistDtos;
using SoundWave.Entity.Entities;

namespace SoundWave.WebUI.ViewComponents._MusicLayoutViewComponents
{
    public class _MusicLayoutAddToPlaylistModalViewComponent(IPlaylistService _playlistService, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            if(!User.Identity.IsAuthenticated)
            {
                return View(new List<ResultPlaylistDto>());
            }

            var user = await _userManager.GetUserAsync(HttpContext.User);
            var playlists = await _playlistService.GetPlaylistsByUserIdAsync(user.Id);
            return View(playlists);
        }
    }
}

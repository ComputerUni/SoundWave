using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Business.Services.Abstract;
using SoundWave.DTO.PlaylistDtos;
using SoundWave.Entity.Entities;
using SoundWave.WebUI.Extensions;

namespace SoundWave.WebUI.Controllers
{
    [Authorize]
    public class PlaylistController(IPlaylistService _playlistService, IValidator<CreatePlaylistDto> _createValidator, IValidator<UpdatePlaylistDto> _updateValidator, UserManager<AppUser> _userManager) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var playlists = await _playlistService.GetPlaylistsByUserIdAsync(user.Id);
            return View(playlists);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var playlist = await _playlistService.GetPlaylistWithSongsAsync(id);
            if(playlist == null)
            {
                return NotFound();
            }
            return View(playlist);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePlaylistDto dto)
        {
            var user = await _userManager.GetUserAsync(User);
            dto.AppUserId = user.Id;
            var result = await _createValidator.ValidateAsync(dto);
            if(!result.IsValid)
            {
                result.AddToModelState(ModelState);
                return View(dto);
            }
            await _playlistService.CreatePlaylistAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _playlistService.DeletePlaylistAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> AddSong(int playlistId, int songId)
        {
            var user = await _userManager.GetUserAsync(User);
            var userPlaylists = await _playlistService.GetPlaylistsByUserIdAsync(user.Id);

            bool added = await _playlistService.AddSongToPlaylistAsync(playlistId, songId);
            return Json(new
            {
                success = added,
                message = added ? "Şarkı çalma listesine eklendi" : "Bu şarkı zaten çalma listesinde mevcut."
            });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveSong(int playlistId, int songId)
        {
            var user = await _userManager.GetUserAsync(User);
            var userPlaylists = await _playlistService.GetPlaylistsByUserIdAsync(user.Id);

            bool removed = await _playlistService.RemoveSongToPlaylistAsync(playlistId, songId);
            return Json(new
            {
                success = removed,
                message = removed ? "Şarkı çalma listesinden kaldırıldı" : "Şarkı bulunamadı"
            });
        }
    }
}

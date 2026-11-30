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
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var userPlaylists = await _playlistService.GetPlaylistsByUserIdAsync(user.Id);

            if (!userPlaylists.Any(p => p.Id == id))
            {
                return RedirectToAction("AccessDenied", "Auth");
            }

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

        [HttpPost]
        public async Task<IActionResult> Update(UpdatePlaylistDto dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if(user == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var userPlaylists = await _playlistService.GetPlaylistsByUserIdAsync(user.Id);
            if (!userPlaylists.Any(p => p.Id == dto.Id))
            {
                return RedirectToAction("AccessDenied", "Auth");
            }

            var result = await _updateValidator.ValidateAsync(dto);
            if(!result.IsValid)
            {
                TempData["PlaylistError"] = result.Errors.First().ErrorMessage;
                return RedirectToAction(nameof(Detail), new { id = dto.Id });
            }

            await _playlistService.UpdatePlaylistAsync(dto);
            return RedirectToAction(nameof(Detail), new { id = dto.Id });

            

        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var userPlaylists = await _playlistService.GetPlaylistsByUserIdAsync(user.Id);

            if (!userPlaylists.Any(p => p.Id == id))
            {
                return RedirectToAction("AccessDenied", "Auth");
            }

            await _playlistService.DeletePlaylistAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> AddSong(int playlistId, int songId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Json(new { success = false, message = "Oturum süreniz dolmuş, lütfen tekrar giriş yapın." });
            }

            var userPlaylists = await _playlistService.GetPlaylistsByUserIdAsync(user.Id);

            if (!userPlaylists.Any(p => p.Id == playlistId))
            {
                return Json(new { success = false, message = "Bu çalma listesi üzerinde işlem yapma yetkiniz yoktur." });
            }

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

            if (user == null)
            {
                return Json(new { success = false, message = "Oturum süreniz dolmuş, lütfen tekrar giriş yapın." });
            }

            var userPlaylists = await _playlistService.GetPlaylistsByUserIdAsync(user.Id);
            if(!userPlaylists.Any(p => p.Id == playlistId))
            {
                return Json(new { success = false, message = "Bu çalma listesi üzerinde işlem yapma yetkiniz yoktur." });
            }

            bool removed = await _playlistService.RemoveSongToPlaylistAsync(playlistId, songId);
            return Json(new
            {
                success = removed,
                message = removed ? "Şarkı çalma listesinden kaldırıldı" : "Şarkı bulunamadı"
            });
        }
    }
}

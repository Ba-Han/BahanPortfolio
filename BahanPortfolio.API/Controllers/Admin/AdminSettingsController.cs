using BahanPortfolio.API.Data;
using BahanPortfolio.API.DTOs;
using BahanPortfolio.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static BahanPortfolio.API.DTOs.SettingsDtos;

namespace BahanPortfolio.API.Controllers.Admin
{
	[Authorize(Roles = "Admin")]
	[Route("api/admin/settings")]
	[ApiController]
	public class AdminSettingsController : ControllerBase
	{
		private readonly PortfolioDbContext _context;
		private readonly IWebHostEnvironment _env;

		private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
		private static readonly string[] AllowedCvExtensions = [".pdf"];
		private const long MaxImageSizeBytes = 5 * 1024 * 1024; // 5 MB
		private const long MaxCvSizeBytes = 10 * 1024 * 1024;   // 10 MB

		public AdminSettingsController(PortfolioDbContext context, IWebHostEnvironment env)
		{
			_context = context;
			_env = env;
		}

		// GET: /api/admin/settings
		[HttpGet]
		public async Task<ActionResult<IEnumerable<SettingsResponseDto>>> GetAllSettingsForAdmin()
		{
			var settingsList = await _context.Settings
				.AsNoTracking()
				.OrderByDescending(s => s.UpdatedAt)
				.Select(s => MapToResponseDto(s))
				.ToListAsync();

			return Ok(settingsList);
		}

		// POST: /api/admin/settings
		[HttpPost]
		public async Task<ActionResult<SettingsResponseDto>> CreateSettings([FromForm] UpdateSettingsRequestDto dto)
		{
			var validationError = ValidateFiles(dto.ProfileImageFile, dto.CvFile);
			if (validationError is not null)
				return BadRequest(new { message = validationError });

			string? profileImageUrl = null;
			if (dto.ProfileImageFile is { Length: > 0 })
				profileImageUrl = await SaveFileAsync(dto.ProfileImageFile, "profile");

			string? cvUrl = null;
			if (dto.CvFile is { Length: > 0 })
				cvUrl = await SaveFileAsync(dto.CvFile, "cv");

			if (dto.IsActive)
				await DeactivateOtherSettingsAsync();

			var settings = new Settings
			{
				EyebrowTitle = dto.EyebrowTitle.Trim(),
				FullName = dto.FullName.Trim(),
				HeroHeadline = dto.HeroHeadline.Trim(),
				HeroDescription = dto.HeroDescription.Trim(),
				CvUrl = cvUrl,
				ProfileImageUrl = profileImageUrl,
				TechnicalDisplayList = dto.TechnicalDisplayList.Trim(),
				FooterCopyrightText = dto.FooterCopyrightText.Trim(),
				Email = dto.Email.Trim(),
				GithubUrl = string.IsNullOrWhiteSpace(dto.GithubUrl) ? null : dto.GithubUrl.Trim(),
				LinkedInUrl = string.IsNullOrWhiteSpace(dto.LinkedInUrl) ? null : dto.LinkedInUrl.Trim(),
				IsActive = dto.IsActive,
				UpdatedAt = DateTime.UtcNow
			};

			_context.Settings.Add(settings);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetAllSettingsForAdmin), new { id = settings.Id }, MapToResponseDto(settings));
		}

		// PATCH: /api/admin/settings/{id}
		[HttpPatch("{id}")]
		public async Task<ActionResult<SettingsResponseDto>> UpdateSettings(int id, [FromForm] UpdateSettingsRequestDto dto)
		{
			var settings = await _context.Settings.FindAsync(id);
			if (settings is null)
				return NotFound(new { message = $"Settings with ID {id} not found." });

			var validationError = ValidateFiles(dto.ProfileImageFile, dto.CvFile);
			if (validationError is not null)
				return BadRequest(new { message = validationError });

			// Handle Profile Image update or removal
			if (dto.ProfileImageFile is { Length: > 0 })
			{
				DeleteOldFile(settings.ProfileImageUrl);
				settings.ProfileImageUrl = await SaveFileAsync(dto.ProfileImageFile, "profile");
			}
			else if (dto.RemoveProfileImage)
			{
				DeleteOldFile(settings.ProfileImageUrl);
				settings.ProfileImageUrl = null;
			}

			// Handle CV update or removal
			if (dto.CvFile is { Length: > 0 })
			{
				DeleteOldFile(settings.CvUrl);
				settings.CvUrl = await SaveFileAsync(dto.CvFile, "cv");
			}
			else if (dto.RemoveCv)
			{
				DeleteOldFile(settings.CvUrl);
				settings.CvUrl = null;
			}

			if (dto.IsActive && !settings.IsActive)
				await DeactivateOtherSettingsAsync(id);

			settings.EyebrowTitle = dto.EyebrowTitle.Trim();
			settings.FullName = dto.FullName.Trim();
			settings.HeroHeadline = dto.HeroHeadline.Trim();
			settings.HeroDescription = dto.HeroDescription.Trim();
			settings.TechnicalDisplayList = dto.TechnicalDisplayList.Trim();
			settings.FooterCopyrightText = dto.FooterCopyrightText.Trim();
			settings.Email = dto.Email.Trim();
			settings.GithubUrl = string.IsNullOrWhiteSpace(dto.GithubUrl) ? null : dto.GithubUrl.Trim();
			settings.LinkedInUrl = string.IsNullOrWhiteSpace(dto.LinkedInUrl) ? null : dto.LinkedInUrl.Trim();
			settings.IsActive = dto.IsActive;
			settings.UpdatedAt = DateTime.UtcNow;

			await _context.SaveChangesAsync();

			return Ok(MapToResponseDto(settings));
		}

		// DELETE: /api/admin/settings/delete/{id} 
		[HttpDelete("delete/{id}")]
		public async Task<IActionResult> DeleteSettings(int id)
		{
			var settings = await _context.Settings.FindAsync(id);
			if (settings is null)
				return NotFound(new { message = $"Settings with ID {id} not found." });

			DeleteOldFile(settings.ProfileImageUrl);
			DeleteOldFile(settings.CvUrl);

			_context.Settings.Remove(settings);
			await _context.SaveChangesAsync();

			return NoContent();
		}

		#region Helper Methods

		private static SettingsResponseDto MapToResponseDto(Settings s) => new()
		{
			Id = s.Id,
			EyebrowTitle = s.EyebrowTitle,
			FullName = s.FullName,
			HeroHeadline = s.HeroHeadline,
			HeroDescription = s.HeroDescription,
			CvUrl = s.CvUrl,
			ProfileImageUrl = s.ProfileImageUrl,
			TechnicalDisplayList = s.TechnicalDisplayList,
			FooterCopyrightText = s.FooterCopyrightText,
			Email = s.Email,
			GithubUrl = s.GithubUrl,
			LinkedInUrl = s.LinkedInUrl,
			IsActive = s.IsActive,
			UpdatedAt = s.UpdatedAt
		};

		private string EnsureUploadFolder(string subFolder)
		{
			var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
			var targetFolder = Path.Combine(webRoot, "uploads", subFolder);

			if (!Directory.Exists(targetFolder))
				Directory.CreateDirectory(targetFolder);

			return targetFolder;
		}

		private static string? ValidateFiles(IFormFile? imageFile, IFormFile? cvFile)
		{
			if (imageFile is { Length: > 0 })
			{
				if (imageFile.Length > MaxImageSizeBytes)
					return "Profile image size cannot exceed 5 MB.";

				var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
				if (!AllowedImageExtensions.Contains(ext))
					return "Invalid profile image format. Allowed formats: .jpg, .jpeg, .png, .webp.";
			}

			if (cvFile is { Length: > 0 })
			{
				if (cvFile.Length > MaxCvSizeBytes)
					return "CV file size cannot exceed 10 MB.";

				var ext = Path.GetExtension(cvFile.FileName).ToLowerInvariant();
				if (!AllowedCvExtensions.Contains(ext))
					return "Invalid CV file format. Only .pdf files are allowed.";
			}

			return null;
		}

		private async Task<string> SaveFileAsync(IFormFile file, string subFolder)
		{
			var targetFolder = EnsureUploadFolder(subFolder);
			var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
			var fileName = $"{Guid.NewGuid():N}{ext}";
			var filePath = Path.Combine(targetFolder, fileName);

			await using var stream = new FileStream(filePath, FileMode.Create);
			await file.CopyToAsync(stream);

			return $"/uploads/{subFolder}/{fileName}";
		}

		private void DeleteOldFile(string? relativeUrl)
		{
			if (string.IsNullOrWhiteSpace(relativeUrl)) return;

			var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
			var fullPath = Path.Combine(webRoot, relativeUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

			if (System.IO.File.Exists(fullPath))
				System.IO.File.Delete(fullPath);
		}

		private async Task DeactivateOtherSettingsAsync(int? excludeId = null)
		{
			var activeRecords = await _context.Settings
				.Where(s => s.IsActive && (!excludeId.HasValue || s.Id != excludeId.Value))
				.ToListAsync();

			foreach (var record in activeRecords)
				record.IsActive = false;
		}

		#endregion
	}
}
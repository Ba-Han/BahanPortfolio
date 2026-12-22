using BahanPortfolio.API.Data;
using BahanPortfolio.API.DTOs;
using BahanPortfolio.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BahanPortfolio.API.Controllers.Admin
{
	[Authorize(Roles = "Admin")]
	[Route("api/admin/projects")]
	[ApiController]
	public class AdminProjectsController : ControllerBase
	{
		private readonly PortfolioDbContext _context;

		public AdminProjectsController(PortfolioDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<Project>>> GetProjects()
		{
			var projects = await _context.Projects.OrderBy(p => p.DisplayOrder).ToListAsync();

			return Ok(projects);
		}

		[HttpPost]
		public async Task<ActionResult<Project>> CreateProject(Project project)
		{
			project.CreatedAt = DateTime.UtcNow;

			_context.Projects.Add(project);

			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetProjects), new { id = project.Id }, project);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<Project>> GetProject(int id)
		{
			var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id);

			if (project == null)
			{
				return NotFound();
			}

			return Ok(project);
		}

		[HttpPatch("{id}")]
		public async Task<IActionResult> UpdateProject(int id, [FromBody] Project project)
		{
			if (project == null)
			{
				return BadRequest();
			}

			var existingProject = await _context.Projects
				.FirstOrDefaultAsync(p => p.Id == id);

			if (existingProject == null)
			{
				return NotFound();
			}

			// Keep the old image URL before replacing it.
			var oldImageUrl = existingProject.ImageUrl;

			existingProject.Title = project.Title;
			existingProject.Description = project.Description;
			existingProject.Challenge = project.Challenge;
			existingProject.Solution = project.Solution;
			existingProject.ImageUrl = project.ImageUrl;
			existingProject.ProjectUrl = project.ProjectUrl;
			existingProject.GithubUrl = project.GithubUrl;
			existingProject.Technologies = project.Technologies;
			existingProject.DisplayOrder = project.DisplayOrder;
			existingProject.IsVisible = project.IsVisible;
			existingProject.StartYear = project.StartYear;
			existingProject.EndYear = project.EndYear;
			existingProject.UpdatedAt = DateTime.UtcNow;

			await _context.SaveChangesAsync();

			// Delete the old local image only if
			// the image URL has actually changed.
			if (!string.Equals(
					oldImageUrl,
					existingProject.ImageUrl,
					StringComparison.OrdinalIgnoreCase))
			{
				await DeleteUploadedImage(
					oldImageUrl,
					id);
			}

			return Ok(existingProject);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteProject(int id)
		{
			var project = await _context.Projects
				.FirstOrDefaultAsync(p => p.Id == id);

			if (project == null)
			{
				return NotFound();
			}

			// Keep the image URL before deleting the project.
			var imageUrl = project.ImageUrl;

			_context.Projects.Remove(project);

			await _context.SaveChangesAsync();

			// Delete the local uploaded image only if
			// no other project is using it.
			await DeleteUploadedImage(imageUrl);

			// Returns HTTP 200 OK with a confirmation object
			return Ok(new
			{
				success = true,
				message = $"Project with ID {id} was deleted successfully.",
				deletedId = id
			});
		}

		[HttpPost("upload-image")]
		public async Task<IActionResult> UploadProjectImage([FromForm] UploadProjectImageDto request)
		{
			if (request.File == null || request.File.Length == 0)
			{
				return BadRequest(new
				{
					message = "Please select an image file."
				});
			}

			// Maximum file size: 5 MB
			const long maxFileSize = 5 * 1024 * 1024;

			if (request.File.Length > maxFileSize)
			{
				return BadRequest(new
				{
					message = "Image size must not exceed 5 MB."
				});
			}

			// Allowed extensions and MIME types
			var allowedExtensions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
			{
				{ ".jpg", "image/jpeg" },
				{ ".jpeg", "image/jpeg" },
				{ ".png", "image/png" },
				{ ".webp", "image/webp" }
			};

			var extension = Path
				.GetExtension(request.File.FileName)
				.ToLowerInvariant();

			if (!allowedExtensions.TryGetValue(
					extension,
					out var expectedContentType))
			{
				return BadRequest(new
				{
					message = "Only JPG, JPEG, PNG and WEBP images are allowed."
				});
			}

			// Validate MIME type
			if (!string.Equals(
					request.File.ContentType,
					expectedContentType,
					StringComparison.OrdinalIgnoreCase))
			{
				return BadRequest(new
				{
					message = "The uploaded file is not a valid image type."
				});
			}

			// Validate actual image signature
			var isValidImage = await IsValidImageSignature(request.File, extension);

			if (!isValidImage)
			{
				return BadRequest(new
				{
					message = "The uploaded file does not appear to be a valid image."
				});
			}

			// Upload folder
			var uploadFolder = Path.Combine(
				Directory.GetCurrentDirectory(),
				"wwwroot",
				"uploads",
				"projects"
			);

			Directory.CreateDirectory(uploadFolder);

			// Generate unique filename
			var uniqueFileName = $"{Guid.NewGuid():N}{extension}";

			var filePath = Path.Combine(
				uploadFolder,
				uniqueFileName
			);

			// Save file
			await using (var stream = new FileStream(filePath, FileMode.Create))
			{
				await request.File.CopyToAsync(stream);
			}

			// URL stored in Project.ImageUrl
			var imageUrl = $"/uploads/projects/{uniqueFileName}";

			return Ok(new
			{
				message = "Image uploaded successfully.",
				imageUrl
			});
		}

		private static async Task<bool> IsValidImageSignature(IFormFile file, string extension)
		{
			await using var stream = file.OpenReadStream();

			var header = new byte[12];

			var bytesRead = await stream.ReadAsync(header, 0, header.Length);

			if (extension == ".jpg" || extension == ".jpeg")
			{
				return bytesRead >= 3 &&
					   header[0] == 0xFF &&
					   header[1] == 0xD8 &&
					   header[2] == 0xFF;
			}

			if (extension == ".png")
			{
				return bytesRead >= 8 &&
					   header[0] == 0x89 &&
					   header[1] == 0x50 &&
					   header[2] == 0x4E &&
					   header[3] == 0x47 &&
					   header[4] == 0x0D &&
					   header[5] == 0x0A &&
					   header[6] == 0x1A &&
					   header[7] == 0x0A;
			}

			if (extension == ".webp")
			{
				return bytesRead >= 12 &&
					   header[0] == 'R' &&
					   header[1] == 'I' &&
					   header[2] == 'F' &&
					   header[3] == 'F' &&
					   header[8] == 'W' &&
					   header[9] == 'E' &&
					   header[10] == 'B' &&
					   header[11] == 'P';
			}

			return false;
		}
		
		private async Task DeleteUploadedImage(string? imageUrl, int? excludeProjectId = null)
		{
			if (string.IsNullOrWhiteSpace(imageUrl))
			{
				return;
			}

			// Only delete images that belong to our local uploads folder.
			const string uploadsPrefix = "/uploads/projects/";

			if (!imageUrl.StartsWith(
					uploadsPrefix,
					StringComparison.OrdinalIgnoreCase))
			{
				return;
			}

			// Check whether another project is still using this image.
			var query = _context.Projects
				.Where(p => p.ImageUrl == imageUrl);

			if (excludeProjectId.HasValue)
			{
				query = query.Where(
					p => p.Id != excludeProjectId.Value);
			}

			var imageStillInUse = await query.AnyAsync();

			if (imageStillInUse)
			{
				return;
			}

			// Get only the file name.
			var fileName = Path.GetFileName(imageUrl);

			if (string.IsNullOrWhiteSpace(fileName))
			{
				return;
			}

			var uploadFolder = Path.Combine(
				Directory.GetCurrentDirectory(),
				"wwwroot",
				"uploads",
				"projects"
			);

			var filePath = Path.Combine(
				uploadFolder,
				fileName
			);

			if (System.IO.File.Exists(filePath))
			{
				System.IO.File.Delete(filePath);
			}
		}
	}
}

using BahanPortfolio.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace BahanPortfolio.API.Data
{
	public class PortfolioDbContext : IdentityDbContext
	{
		public PortfolioDbContext(DbContextOptions<PortfolioDbContext> options)
		: base(options)
		{
		}

		public DbSet<Project> Projects { get; set; }
		public DbSet<ContactMessage> ContactMessages { get; set; }
		public DbSet<SkillCategory> SkillCategories { get; set; }
		public DbSet<Settings> Settings { get; set; }
	}
}

namespace BahanPortfolio.API.DTOs
{
	public class DashboardStatsResponse
	{
		public int TotalProjects { get; set; }
		public int VisibleProjects { get; set; }
		public int TotalMessages { get; set; }
		public int UnreadMessages { get; set; }
	}
}

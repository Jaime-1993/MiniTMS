namespace MiniTMS.Blazor.Models
{
    public class DashboardSummaryDto
    {
        public int Pending { get; set; }
        public int InTransit { get; set; }
        public int Delivered { get; set; }
    }
}
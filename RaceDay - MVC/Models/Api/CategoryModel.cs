namespace RaceDay.Mvc.Models.Api
{
    // GET/POST /api/events/{eventId}/categories, PUT /api/categories/{id}
    public class CategoryModel
    {
        public int CategoryId { get; set; }
        public int EventId { get; set; }
        public string CategoryType { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
    }
}

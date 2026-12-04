using RaceDay___MS.Model;

namespace RaceDay___MS.DTOs
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation
    // https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.allowedvaluesattribute
    public class CategoryResponseDto
    {
        public int CategoryId { get; set; }

        public int EventId { get; set; }

        public string CategoryType { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public static CategoryResponseDto FromEntity(Category category) => new()
        {
            CategoryId = category.CategoryId,
            EventId = category.EventId,
            CategoryType = category.CategoryType,
            CategoryName = category.CategoryName
        };
    }
}

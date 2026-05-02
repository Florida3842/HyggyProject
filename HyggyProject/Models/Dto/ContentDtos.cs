namespace HyggyProject.Models.Dto
{
    public class TranslationsDto
    {
        public Dictionary<string, string> Routes { get; set; } = new();
        public Dictionary<string, string> Categories { get; set; } = new();
    }

    public class StoreScheduleEntryDto
    {
        public string Start { get; set; } = string.Empty;
        public string End { get; set; } = string.Empty;
    }

    public class StoreScheduleDto
    {
        public StoreScheduleEntryDto Mon { get; set; } = new();
        public StoreScheduleEntryDto Tue { get; set; } = new();
        public StoreScheduleEntryDto Wed { get; set; } = new();
        public StoreScheduleEntryDto Thu { get; set; } = new();
        public StoreScheduleEntryDto Fri { get; set; } = new();
        public StoreScheduleEntryDto Sat { get; set; } = new();
        public StoreScheduleEntryDto Sun { get; set; } = new();
    }

    public class StoreDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public StoreScheduleDto Schedule { get; set; } = new();
        public decimal TotalProductsSum { get; set; }
    }
}

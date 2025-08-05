namespace AlkhirStores.DTO
{
    public class ProductDTO
    {
        public int?    ItemId           { get; set; }
        public string Name             { get; set; }
        public double? Price            { get; set; }
        public int?    Quantity         { get; set; }
        public string? Description      { get; set; }
        public int?    ItemCategoryId   { get; set; }
        public string? ItemCategoryName { get; set; }
        public string? ImagePath        { get; set; }
    }
}

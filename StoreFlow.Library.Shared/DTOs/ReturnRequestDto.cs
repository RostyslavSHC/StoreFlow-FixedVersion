namespace StoreFlow.Library.Shared.DTOs
{
    public class ReturnRequestDto
    {
        public string Reason { get; set; } = string.Empty;
        public List<int> SelectedItemIds { get; set; } = new();
    }
}


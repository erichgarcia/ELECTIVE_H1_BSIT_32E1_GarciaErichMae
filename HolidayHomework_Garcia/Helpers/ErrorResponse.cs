namespace HolidayHomework_Garcia.Helpers
{
    public class ErrorResponse
    {
        public string Error { get; set; } = "BadRequest";
        public string Message { get; set; } = "Validation failed.";
        public List<string> Details { get; set; } = new();
    }
}
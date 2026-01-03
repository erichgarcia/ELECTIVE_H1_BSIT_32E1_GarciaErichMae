using HolidayHomework_Garcia.Models;

namespace HolidayHomework_Garcia.Services
{
    public static class ResolutionStore
    {
        public static List<Resolution> Resolutions = new()
    {
        new Resolution
        {
            Id = 1,
            Title = "Walk 20 minutes daily",
            IsDone = false,
            CreatedAt = DateTime.UtcNow
        },
        new Resolution
        {
            Id = 2,
            Title = "Run 20 minutes daily",
            IsDone = true,
            CreatedAt = DateTime.UtcNow
        }
    };

        public static int NextId => Resolutions.Any()
            ? Resolutions.Max(r => r.Id) + 1
            : 1;
    }
}
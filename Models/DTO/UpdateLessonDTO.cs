namespace EdzőteremApi.Models.DTO
{
    public class UpdateLessonDTO
    {
        public string? Name { get; set; }

        public string? Trainer { get; set; }

        public int? DurationMinutes { get; set; }

        public int? Level { get; set; }
    }
}

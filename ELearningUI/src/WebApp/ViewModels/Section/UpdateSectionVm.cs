namespace WebApp.ViewModels.Section
{
    public class UpdateSectionVm
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Name { get; set; } = null!;

        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }
        public string? JsonSectionVm { get; set; }
        public string? OriginalName { get; set; }
    }
}

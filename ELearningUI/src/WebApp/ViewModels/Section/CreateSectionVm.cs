namespace WebApp.ViewModels.Section
{
    public class CreateSectionVm
    {
        public Guid CourseId { get; set; }
        public string Name { get; set; } = null!;

        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }
    }
}

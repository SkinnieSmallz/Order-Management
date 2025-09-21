namespace AngularDemoAPI.Models.DTOs
{
    public class LoadResultDto<T>
    {
        public IEnumerable<T> Data { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public object? Summary { get; set; }
        public object? GroupCount { get; set; }
    }
}

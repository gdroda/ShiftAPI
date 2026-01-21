namespace ShiftAPI.Models
{
    public class Shift
    {
        public int Id { get; set; }
        public DateTime ShiftStart { get; set; }
        public DateTime ShiftEnd { get; set; }
        public int ShiftDuration { get; set; }
    }
}

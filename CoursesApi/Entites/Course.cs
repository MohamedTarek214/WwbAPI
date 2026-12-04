using System.ComponentModel.DataAnnotations.Schema;

namespace CoursesApi.Entites
{
    public class Course
    {
        public int ID { get; set; }
        public string? Crs_name { get; set; }
        public string? crs_desc { get; set; }
        public int? Duration { get; set; }
        public int? DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

    }
}

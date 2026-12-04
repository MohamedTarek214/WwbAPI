using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace CoursesApi.Entites
{
    public class Department
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [JsonIgnore]
        public int stID { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }

        [JsonIgnore]
        public List<Course> Courses { get; set; } = new List<Course>();

        [NotMapped]
        public int NumberOfCourses => Courses?.Count ?? 0;
    }
}

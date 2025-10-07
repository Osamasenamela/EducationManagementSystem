using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EducationManagementSystem.Models
{
    public class Class
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Section { get; set; } = string.Empty;

        [Required]
        public int AcademicYear { get; set; }

        [Required]
        public int Capacity { get; set; }

        public int? ClassTeacherId { get; set; }
        [ForeignKey("ClassTeacherId")]
        public virtual Teacher? ClassTeacher { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        [StringLength(500)]
        public string? Notes { get; set; }

        // Navigation properties
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
        public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        [NotMapped]
        public string FullName => $"{Name} - {Section} ({AcademicYear})";
    }
}


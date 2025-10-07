using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EducationManagementSystem.Models
{
    public class Grade
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public virtual Student Student { get; set; } = null!;

        [Required]
        public int SubjectId { get; set; }
        [ForeignKey("SubjectId")]
        public virtual Subject Subject { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Range(0, 100)]
        public decimal Marks { get; set; }

        [Required]
        [StringLength(20)]
        public string GradeType { get; set; } = string.Empty; // Quiz, Assignment, Midterm, Final, etc.

        [Required]
        public DateTime ExamDate { get; set; }

        [StringLength(500)]
        public string? Comments { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int? CreatedByTeacherId { get; set; }
        [ForeignKey("CreatedByTeacherId")]
        public virtual Teacher? CreatedByTeacher { get; set; }

        [NotMapped]
        public string LetterGrade
        {
            get
            {
                return Marks switch
                {
                    >= 90 => "A+",
                    >= 85 => "A",
                    >= 80 => "A-",
                    >= 75 => "B+",
                    >= 70 => "B",
                    >= 65 => "B-",
                    >= 60 => "C+",
                    >= 55 => "C",
                    >= 50 => "C-",
                    >= 45 => "D",
                    _ => "F"
                };
            }
        }
    }
}


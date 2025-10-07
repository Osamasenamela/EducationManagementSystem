using EducationManagementSystem.Data;
using EducationManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EducationManagementSystem.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var reportData = new ReportDashboardViewModel
            {
                TotalStudents = await _context.Students.CountAsync(s => s.IsActive),
                TotalTeachers = await _context.Teachers.CountAsync(t => t.IsActive),
                TotalClasses = await _context.Classes.CountAsync(c => c.IsActive),
                TotalSubjects = await _context.Subjects.CountAsync(s => s.IsActive)
            };

            return View(reportData);
        }

        public async Task<IActionResult> ClassReport(int? classId, int? academicYear)
        {
            var classes = await _context.Classes
                .Where(c => c.IsActive)
                .ToListAsync();

            ViewData["ClassId"] = new SelectList(classes, "Id", "FullName", classId);
            ViewData["AcademicYear"] = academicYear ?? DateTime.Now.Year;

            if (!classId.HasValue)
            {
                return View(new List<ClassReportViewModel>());
            }

            var classEntity = await _context.Classes
                .Include(c => c.Students)
                .Include(c => c.Subjects)
                .FirstOrDefaultAsync(c => c.Id == classId);

            if (classEntity == null)
            {
                return NotFound();
            }

            var students = await _context.Students
                .Include(s => s.Grades)
                    .ThenInclude(g => g.Subject)
                .Include(s => s.Attendances)
                .Where(s => s.ClassId == classId && s.IsActive)
                .ToListAsync();

            var reportData = students.Select(student => new ClassReportViewModel
            {
                Student = student,
                AverageGrade = student.Grades.Any() ? student.Grades.Average(g => g.Marks) : 0,
                TotalGrades = student.Grades.Count,
                AttendanceRate = CalculateAttendanceRate(student.Attendances.ToList()),
                TotalAbsences = student.Attendances.Count(a => a.Status == AttendanceStatus.Absent)
            }).OrderByDescending(r => r.AverageGrade).ToList();

            return View(reportData);
        }

        public async Task<IActionResult> AttendanceReport(int? classId, DateTime? startDate, DateTime? endDate)
        {
            var classes = await _context.Classes
                .Where(c => c.IsActive)
                .ToListAsync();

            ViewData["ClassId"] = new SelectList(classes, "Id", "FullName", classId);
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            if (!classId.HasValue)
            {
                return View(new List<AttendanceReportViewModel>());
            }

            var query = _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Class)
                .Where(a => a.ClassId == classId);

            if (startDate.HasValue)
            {
                query = query.Where(a => a.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(a => a.Date <= endDate.Value);
            }

            var attendances = await query.ToListAsync();

            var reportData = attendances
                .GroupBy(a => a.Student)
                .Select(g => new AttendanceReportViewModel
                {
                    Student = g.Key,
                    TotalDays = g.Count(),
                    PresentDays = g.Count(a => a.Status == AttendanceStatus.Present),
                    AbsentDays = g.Count(a => a.Status == AttendanceStatus.Absent),
                    LateDays = g.Count(a => a.Status == AttendanceStatus.Late),
                    ExcusedDays = g.Count(a => a.Status == AttendanceStatus.Excused),
                    AttendanceRate = g.Count() > 0 ? (decimal)g.Count(a => a.Status == AttendanceStatus.Present) / g.Count() * 100 : 0
                })
                .OrderBy(r => r.Student.FullName)
                .ToList();

            return View(reportData);
        }

        public async Task<IActionResult> GradeReport(int? classId, int? subjectId)
        {
            var classes = await _context.Classes
                .Where(c => c.IsActive)
                .ToListAsync();

            var subjects = await _context.Subjects
                .Where(s => s.IsActive)
                .ToListAsync();

            ViewData["ClassId"] = new SelectList(classes, "Id", "FullName", classId);
            ViewData["SubjectId"] = new SelectList(subjects, "Id", "Name", subjectId);

            if (!classId.HasValue)
            {
                return View(new List<GradeReportViewModel>());
            }

            var query = _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .Where(g => g.Student.ClassId == classId);

            if (subjectId.HasValue)
            {
                query = query.Where(g => g.SubjectId == subjectId);
            }

            var grades = await query.ToListAsync();

            var reportData = grades
                .GroupBy(g => g.Student)
                .Select(g => new GradeReportViewModel
                {
                    Student = g.Key,
                    Subject = g.First().Subject,
                    AverageGrade = g.Average(gr => gr.Marks),
                    HighestGrade = g.Max(gr => gr.Marks),
                    LowestGrade = g.Min(gr => gr.Marks),
                    TotalGrades = g.Count(),
                    LatestGrade = g.OrderByDescending(gr => gr.ExamDate).First()
                })
                .OrderByDescending(r => r.AverageGrade)
                .ToList();

            return View(reportData);
        }

        private decimal CalculateAttendanceRate(List<Attendance> attendances)
        {
            if (!attendances.Any())
                return 0;

            var presentDays = attendances.Count(a => a.Status == AttendanceStatus.Present);
            return (decimal)presentDays / attendances.Count * 100;
        }
    }

    public class ReportDashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalClasses { get; set; }
        public int TotalSubjects { get; set; }
    }

    public class ClassReportViewModel
    {
        public Student Student { get; set; } = null!;
        public decimal AverageGrade { get; set; }
        public int TotalGrades { get; set; }
        public decimal AttendanceRate { get; set; }
        public int TotalAbsences { get; set; }
    }

    public class AttendanceReportViewModel
    {
        public Student Student { get; set; } = null!;
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int LateDays { get; set; }
        public int ExcusedDays { get; set; }
        public decimal AttendanceRate { get; set; }
    }

    public class GradeReportViewModel
    {
        public Student Student { get; set; } = null!;
        public Subject? Subject { get; set; }
        public decimal AverageGrade { get; set; }
        public decimal HighestGrade { get; set; }
        public decimal LowestGrade { get; set; }
        public int TotalGrades { get; set; }
        public Grade LatestGrade { get; set; } = null!;
    }
}

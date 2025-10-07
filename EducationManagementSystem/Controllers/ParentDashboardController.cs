using EducationManagementSystem.Data;
using EducationManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EducationManagementSystem.Controllers
{
    [Authorize]
    public class ParentDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ParentDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? studentId)
        {
            // Get current user's children
            var currentUser = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);

            if (currentUser?.ParentId == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var parent = await _context.Parents
                .Include(p => p.Students)
                    .ThenInclude(s => s.Class)
                .FirstOrDefaultAsync(p => p.Id == currentUser.ParentId);

            if (parent == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var students = parent.Students.Where(s => s.IsActive).ToList();

            if (!students.Any())
            {
                ViewBag.Message = "No students found for this parent account.";
                return View(new ParentDashboardViewModel());
            }

            // If no specific student selected, show the first one
            if (!studentId.HasValue)
            {
                studentId = students.First().Id;
            }

            var selectedStudent = students.FirstOrDefault(s => s.Id == studentId);
            if (selectedStudent == null)
            {
                return RedirectToAction("Index", "Home");
            }

            // Get student's academic data
            var grades = await _context.Grades
                .Include(g => g.Subject)
                .Where(g => g.StudentId == selectedStudent.Id)
                .OrderByDescending(g => g.ExamDate)
                .ToListAsync();

            var attendances = await _context.Attendances
                .Include(a => a.Class)
                .Where(a => a.StudentId == selectedStudent.Id)
                .OrderByDescending(a => a.Date)
                .Take(30) // Last 30 days
                .ToListAsync();

            var recentGrades = grades.Take(10).ToList();
            var attendanceStats = CalculateAttendanceStats(attendances);

            var viewModel = new ParentDashboardViewModel
            {
                Students = students,
                SelectedStudent = selectedStudent,
                RecentGrades = recentGrades,
                AttendanceStats = attendanceStats,
                RecentAttendances = attendances.Take(10).ToList()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> StudentDetails(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Parent)
                .Include(s => s.Grades)
                    .ThenInclude(g => g.Subject)
                .Include(s => s.Attendances)
                .FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
            {
                return NotFound();
            }

            var grades = student.Grades.OrderByDescending(g => g.ExamDate).ToList();
            var attendances = student.Attendances.OrderByDescending(a => a.Date).ToList();

            var viewModel = new StudentDetailsViewModel
            {
                Student = student,
                Grades = grades,
                Attendances = attendances,
                AttendanceStats = CalculateAttendanceStats(attendances)
            };

            return View(viewModel);
        }

        private AttendanceStats CalculateAttendanceStats(List<Attendance> attendances)
        {
            if (!attendances.Any())
            {
                return new AttendanceStats();
            }

            var totalDays = attendances.Count;
            var presentDays = attendances.Count(a => a.Status == AttendanceStatus.Present);
            var absentDays = attendances.Count(a => a.Status == AttendanceStatus.Absent);
            var lateDays = attendances.Count(a => a.Status == AttendanceStatus.Late);
            var excusedDays = attendances.Count(a => a.Status == AttendanceStatus.Excused);

            return new AttendanceStats
            {
                TotalDays = totalDays,
                PresentDays = presentDays,
                AbsentDays = absentDays,
                LateDays = lateDays,
                ExcusedDays = excusedDays,
                AttendancePercentage = totalDays > 0 ? (decimal)presentDays / totalDays * 100 : 0
            };
        }
    }

    public class ParentDashboardViewModel
    {
        public List<Student> Students { get; set; } = new List<Student>();
        public Student? SelectedStudent { get; set; }
        public List<Grade> RecentGrades { get; set; } = new List<Grade>();
        public List<Attendance> RecentAttendances { get; set; } = new List<Attendance>();
        public AttendanceStats AttendanceStats { get; set; } = new AttendanceStats();
    }

    public class StudentDetailsViewModel
    {
        public Student Student { get; set; } = null!;
        public List<Grade> Grades { get; set; } = new List<Grade>();
        public List<Attendance> Attendances { get; set; } = new List<Attendance>();
        public AttendanceStats AttendanceStats { get; set; } = new AttendanceStats();
    }

    public class AttendanceStats
    {
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int LateDays { get; set; }
        public int ExcusedDays { get; set; }
        public decimal AttendancePercentage { get; set; }
    }
}

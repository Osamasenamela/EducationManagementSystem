using EducationManagementSystem.Data;
using EducationManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EducationManagementSystem.Controllers
{
    [Authorize]
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Attendance
        public async Task<IActionResult> Index(DateTime? date, int? classId)
        {
            var query = _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Class)
                .Include(a => a.MarkedByTeacher)
                .AsQueryable();

            if (date.HasValue)
            {
                query = query.Where(a => a.Date.Date == date.Value.Date);
            }

            if (classId.HasValue)
            {
                query = query.Where(a => a.ClassId == classId.Value);
            }

            var attendances = await query.OrderByDescending(a => a.Date).ToListAsync();

            ViewData["ClassId"] = new SelectList(await _context.Classes.Where(c => c.IsActive).ToListAsync(), "Id", "FullName", classId);
            ViewData["SelectedDate"] = date?.ToString("yyyy-MM-dd");
            ViewData["SelectedClassId"] = classId;

            return View(attendances);
        }

        // GET: Attendance/Mark
        public async Task<IActionResult> Mark(DateTime? date, int? classId)
        {
            if (!date.HasValue)
                date = DateTime.Today;

            if (!classId.HasValue)
            {
                ViewData["ClassId"] = new SelectList(await _context.Classes.Where(c => c.IsActive).ToListAsync(), "Id", "FullName");
                return View(new List<AttendanceViewModel>());
            }

            var students = await _context.Students
                .Where(s => s.ClassId == classId && s.IsActive)
                .ToListAsync();

            var existingAttendance = await _context.Attendances
                .Where(a => a.Date.Date == date.Value.Date && a.ClassId == classId)
                .ToListAsync();

            var attendanceViewModels = students.Select(student =>
            {
                var existing = existingAttendance.FirstOrDefault(a => a.StudentId == student.Id);
                return new AttendanceViewModel
                {
                    StudentId = student.Id,
                    StudentName = student.FullName,
                    StudentIdNumber = student.StudentId,
                    Date = date.Value,
                    ClassId = classId.Value,
                    Status = existing?.Status ?? AttendanceStatus.Present,
                    Reason = existing?.Reason
                };
            }).ToList();

            ViewData["ClassId"] = new SelectList(await _context.Classes.Where(c => c.IsActive).ToListAsync(), "Id", "FullName", classId);
            ViewData["SelectedDate"] = date?.ToString("yyyy-MM-dd");

            return View(attendanceViewModels);
        }

        // POST: Attendance/Mark
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Mark(List<AttendanceViewModel> attendanceViewModels, DateTime date, int classId)
        {
            if (ModelState.IsValid)
            {
                // Remove existing attendance for this date and class
                var existingAttendance = await _context.Attendances
                    .Where(a => a.Date.Date == date.Date && a.ClassId == classId)
                    .ToListAsync();

                _context.Attendances.RemoveRange(existingAttendance);

                // Add new attendance records
                foreach (var attendance in attendanceViewModels)
                {
                    var attendanceRecord = new Attendance
                    {
                        StudentId = attendance.StudentId,
                        ClassId = classId,
                        Date = date,
                        Status = attendance.Status,
                        Reason = attendance.Reason,
                        CreatedDate = DateTime.Now
                    };

                    _context.Attendances.Add(attendanceRecord);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { date = date, classId = classId });
            }

            ViewData["ClassId"] = new SelectList(await _context.Classes.Where(c => c.IsActive).ToListAsync(), "Id", "FullName", classId);
            ViewData["SelectedDate"] = date.ToString("yyyy-MM-dd");
            return View(attendanceViewModels);
        }

        // GET: Attendance/Report
        public async Task<IActionResult> Report(int? studentId, int? classId, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Class)
                .AsQueryable();

            if (studentId.HasValue)
            {
                query = query.Where(a => a.StudentId == studentId.Value);
            }

            if (classId.HasValue)
            {
                query = query.Where(a => a.ClassId == classId.Value);
            }

            if (startDate.HasValue)
            {
                query = query.Where(a => a.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(a => a.Date <= endDate.Value);
            }

            var attendances = await query.OrderBy(a => a.Date).ToListAsync();

            ViewData["StudentId"] = new SelectList(await _context.Students.Where(s => s.IsActive).ToListAsync(), "Id", "FullName", studentId);
            ViewData["ClassId"] = new SelectList(await _context.Classes.Where(c => c.IsActive).ToListAsync(), "Id", "FullName", classId);
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            return View(attendances);
        }
    }

    public class AttendanceViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentIdNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int ClassId { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Reason { get; set; }
    }
}

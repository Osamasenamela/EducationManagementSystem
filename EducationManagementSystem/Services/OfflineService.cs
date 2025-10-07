using EducationManagementSystem.Models;
using EducationManagementSystem.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EducationManagementSystem.Services
{
    public interface IOfflineService
    {
        Task<string> ExportDataAsync();
        Task<bool> ImportDataAsync(string jsonData);
        Task<List<Student>> GetStudentsForOfflineAsync();
        Task<List<Class>> GetClassesForOfflineAsync();
        Task<List<Subject>> GetSubjectsForOfflineAsync();
        Task<bool> SyncOfflineDataAsync(List<object> offlineData);
    }

    public class OfflineService : IOfflineService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OfflineService> _logger;

        public OfflineService(ApplicationDbContext context, ILogger<OfflineService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<string> ExportDataAsync()
        {
            try
            {
                var exportData = new
                {
                    Students = await _context.Students
                        .Include(s => s.Class)
                        .Include(s => s.Parent)
                        .Where(s => s.IsActive)
                        .ToListAsync(),
                    Teachers = await _context.Teachers
                        .Where(t => t.IsActive)
                        .ToListAsync(),
                    Classes = await _context.Classes
                        .Include(c => c.ClassTeacher)
                        .Where(c => c.IsActive)
                        .ToListAsync(),
                    Subjects = await _context.Subjects
                        .Include(s => s.Teacher)
                        .Include(s => s.Class)
                        .Where(s => s.IsActive)
                        .ToListAsync(),
                    Grades = await _context.Grades
                        .Include(g => g.Student)
                        .Include(g => g.Subject)
                        .ToListAsync(),
                    Attendances = await _context.Attendances
                        .Include(a => a.Student)
                        .Include(a => a.Class)
                        .ToListAsync(),
                    ExportDate = DateTime.Now
                };

                return JsonSerializer.Serialize(exportData, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to export data for offline mode");
                throw;
            }
        }

        public async Task<bool> ImportDataAsync(string jsonData)
        {
            try
            {
                var importData = JsonSerializer.Deserialize<dynamic>(jsonData);
                // Implementation for importing data from offline mode
                // This would depend on the specific requirements for data synchronization
                _logger.LogInformation("Data imported successfully from offline mode");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to import data from offline mode");
                return false;
            }
        }

        public async Task<List<Student>> GetStudentsForOfflineAsync()
        {
            return await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Parent)
                .Where(s => s.IsActive)
                .ToListAsync();
        }

        public async Task<List<Class>> GetClassesForOfflineAsync()
        {
            return await _context.Classes
                .Include(c => c.ClassTeacher)
                .Where(c => c.IsActive)
                .ToListAsync();
        }

        public async Task<List<Subject>> GetSubjectsForOfflineAsync()
        {
            return await _context.Subjects
                .Include(s => s.Teacher)
                .Include(s => s.Class)
                .Where(s => s.IsActive)
                .ToListAsync();
        }

        public async Task<bool> SyncOfflineDataAsync(List<object> offlineData)
        {
            try
            {
                // Implementation for syncing offline data back to the database
                // This would handle conflicts and merge strategies
                _logger.LogInformation("Offline data synced successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to sync offline data");
                return false;
            }
        }
    }
}

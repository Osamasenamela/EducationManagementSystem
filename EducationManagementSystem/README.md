# 🎓 Education Management System

A comprehensive ASP.NET Core web application for school administration and tutoring management, designed with special features for rural areas including offline mode and SMS notifications.

## ✨ Features

### Core Functionality
- **Student Management**: Complete student profiles, enrollment tracking, and academic records
- **Teacher Management**: Teacher profiles, qualifications, and class assignments
- **Class Management**: Class creation, student assignments, and academic year tracking
- **Subject Management**: Subject creation, teacher assignments, and curriculum tracking
- **Grade Management**: Grade entry, calculation, and performance tracking
- **Attendance Tracking**: Daily attendance marking and reporting
- **Parent Dashboard**: Dedicated interface for parents to monitor student progress

### Special Features for Rural Areas
- **📱 Offline Mode**: Work without internet connection using local storage
- **📲 SMS Notifications**: Automated SMS alerts for attendance and grades
- **🔄 Data Synchronization**: Automatic sync when connection is restored
- **📊 Comprehensive Reporting**: Class reports, attendance reports, and grade analytics

### Role-Based Access
- **Admin**: Full system access and user management
- **Teacher**: Class and student management, grade entry, attendance marking
- **Student**: View personal grades and attendance
- **Parent**: Monitor child's academic progress and attendance

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd EducationManagementSystem
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Update connection string**
   Edit `appsettings.json` to configure your database connection:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EducationManagementSystem;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

4. **Configure SMS settings (optional)**
   Update Twilio settings in `appsettings.json`:
   ```json
   {
     "Twilio": {
       "AccountSid": "your_twilio_account_sid",
       "AuthToken": "your_twilio_auth_token",
       "PhoneNumber": "your_twilio_phone_number"
     }
   }
   ```

5. **Run database migrations**
   ```bash
   dotnet ef database update
   ```

6. **Run the application**
   ```bash
   dotnet run
   ```

7. **Access the application**
   Navigate to `https://localhost:5001` in your browser

### Default Login
- **Email**: admin@school.com
- **Password**: Admin@123

## 🏗️ Project Structure

```
EducationManagementSystem/
├── Controllers/           # MVC Controllers
│   ├── AccountController.cs
│   ├── StudentsController.cs
│   ├── TeachersController.cs
│   ├── ClassesController.cs
│   ├── SubjectsController.cs
│   ├── GradesController.cs
│   ├── AttendanceController.cs
│   ├── ParentDashboardController.cs
│   └── ReportsController.cs
├── Models/               # Data Models
│   ├── Student.cs
│   ├── Teacher.cs
│   ├── Class.cs
│   ├── Subject.cs
│   ├── Grade.cs
│   ├── Attendance.cs
│   ├── Parent.cs
│   └── ApplicationUser.cs
├── Views/                # Razor Views
│   ├── Account/
│   ├── Students/
│   ├── Teachers/
│   ├── Classes/
│   ├── Subjects/
│   ├── Grades/
│   ├── Attendance/
│   ├── ParentDashboard/
│   └── Reports/
├── Services/             # Business Logic Services
│   ├── SmsService.cs
│   └── OfflineService.cs
├── Data/                 # Database Context
│   └── ApplicationDbContext.cs
└── wwwroot/              # Static Files
    ├── css/
    ├── js/
    │   └── offline.js    # Offline mode support
    └── lib/
```

## 🔧 Configuration

### Database Setup
The application uses Entity Framework Core with SQL Server. The database will be created automatically on first run with seed data including:
- Default admin user
- User roles (Admin, Teacher, Student, Parent)
- Sample data structure

### SMS Configuration
To enable SMS notifications:
1. Sign up for a Twilio account
2. Get your Account SID, Auth Token, and phone number
3. Update the configuration in `appsettings.json`
4. The system will automatically send SMS notifications for:
   - Student absences
   - Grade updates
   - Important announcements

### Offline Mode
The application includes built-in offline support:
- Data is cached locally when online
- Works without internet connection
- Automatic synchronization when connection is restored
- Export/import functionality for data backup

## 📊 Key Features Explained

### Student Management
- Complete student profiles with personal information
- Class assignments and academic year tracking
- Parent information and contact details
- Academic performance monitoring

### Teacher Management
- Teacher profiles with qualifications and experience
- Subject assignments and class management
- Grade entry and attendance marking capabilities
- Performance tracking and reporting

### Attendance System
- Daily attendance marking by class
- Multiple attendance statuses (Present, Absent, Late, Excused)
- Attendance reports and statistics
- SMS notifications for parents

### Grade Management
- Grade entry with multiple grade types (Quiz, Assignment, Midterm, Final)
- Automatic letter grade calculation
- Grade reports and analytics
- Parent notifications via SMS

### Parent Dashboard
- Real-time student progress monitoring
- Attendance tracking and statistics
- Grade reports and performance analytics
- Multi-child support for families

### Reporting System
- Class performance reports
- Attendance analytics
- Grade distribution reports
- Custom date range filtering

## 🌐 Offline Mode Features

### Local Storage
- Student data caching
- Attendance marking offline
- Grade entry without internet
- Data export/import functionality

### Synchronization
- Automatic sync when online
- Conflict resolution
- Data integrity maintenance
- Backup and restore capabilities

## 📱 SMS Integration

### Notification Types
- **Attendance Alerts**: Notify parents of student absences
- **Grade Notifications**: Send grade updates to parents
- **Bulk Messaging**: Send announcements to multiple parents
- **Rural Area Support**: Essential for areas with limited internet

### Configuration
SMS notifications are configured through the Twilio service and can be customized for different scenarios and message templates.

## 🔒 Security Features

- Role-based authentication and authorization
- Password requirements and security policies
- Data validation and sanitization
- Secure API endpoints
- User session management

## 🚀 Deployment

### Production Deployment
1. Update connection strings for production database
2. Configure SMS settings with production Twilio account
3. Set up SSL certificates
4. Configure application settings for production environment
5. Deploy to your preferred hosting platform (Azure, AWS, etc.)

### Docker Support
The application can be containerized using Docker for easy deployment and scaling.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

For support and questions:
- Create an issue in the repository
- Contact the development team
- Check the documentation for common solutions

## 🔮 Future Enhancements

- Mobile app development
- Advanced analytics and AI insights
- Integration with external school systems
- Multi-language support
- Advanced reporting and dashboards
- Video conferencing integration
- Online learning management

---

**Built with ❤️ for educational institutions worldwide**

# Summer Training Management System

A web-based training management system developed as part of my summer training program. The project was created to apply the technical skills and development concepts required during the training period through the implementation of a database-driven web application.

The system provides separate portals for interns and supervisors, allowing them to manage training activities, follow project requirements, monitor progress, and handle related information through a centralized platform.

## Project Overview

The system is designed to support the management of summer training activities by providing dedicated interfaces for interns and supervisors.

Interns can access their profiles, view project information, follow their progress, and review project requirements. Supervisors can manage intern-related information, monitor projects, and follow the progress of training activities.

The application was developed using C#, ASP.NET Web Forms, and Microsoft SQL Server.

## Key Features

### Intern Portal

- Intern login and session management.
- View and update personal profile information.
- View assigned project information.
- View project requirements.
- Track project and training progress.
- Change account password.
- Work with project-related files.

### Supervisor Portal

- Supervisor login and session management.
- View and manage intern information.
- Manage and monitor projects.
- Follow project requirements and their completion status.
- Monitor interns' project progress.
- Access supervisor-related pages and functions.
- Manage training-related information.

### Account Management and Communication

- Forgot password functionality.
- Temporary password generation.
- Sending temporary passwords through email using SMTP.
- Password change functionality.
- Two-factor verification page.
- Email-based team invitations.
- System notification functionality.

## Technologies Used

| Technology | Application |
|---|---|
| C# | Server-side programming and application logic. |
| ASP.NET Web Forms | Web application development framework. |
| .NET Framework | Application development platform. |
| Microsoft SQL Server | Relational database management. |
| ADO.NET | Database connectivity and data operations. |
| SQL | Database queries and data manipulation. |
| HTML5 | Web page structure. |
| CSS3 | Styling and page presentation. |
| JavaScript | Client-side functionality. |
| Bootstrap | Interface components and styling. |
| jQuery | Client-side scripting. |
| SMTP | Email communication. |

## Technical Implementation

The project involved practical implementation of several web development concepts:

- **Server-side development:** Implementing application logic and page functionality using C#.
- **Database integration:** Connecting the application to SQL Server and executing database operations.
- **CRUD operations:** Implementing data creation, retrieval, updating, and deletion.
- **Session management:** Using ASP.NET sessions to maintain user information across pages.
- **Code-behind architecture:** Separating page markup from server-side logic using `.aspx` and `.aspx.cs` files.
- **Master Pages:** Using shared page layouts across different sections of the application.
- **Email integration:** Implementing SMTP functionality for sending emails.
- **Password management:** Implementing temporary password generation and password-related functionality.
- **File handling:** Working with project-related files.
- **Reusable components:** Organizing shared functionality in helper classes.

## Project Structure

The main application directory contains the following components:

```text
tuqa13724App/
│
├── App_Code/
│   └── Shared C# code
│
├── App_Data/
│
├── App_Start/
│   ├── BundleConfig.cs
│   └── RouteConfig.cs
│
├── Content/
│   └── CSS and styling resources
│
├── Scripts/
│   └── JavaScript libraries
│
├── trainingWeb/
│   │
│   ├── Helpers/
│   │   ├── Notification Helper.cs
│   │   └── PasswordHelper.cs
│   │
│   ├── Intern/
│   │   └── Intern portal pages
│   │
│   └── Supervisor/
│       └── Supervisor portal pages
│
├── Global.asax
├── Global.asax.cs
├── Web.config
├── packages.config
├── tuqa13724App.csproj
└── tuqa13724App.sln
```

## Database

The project uses Microsoft SQL Server for relational data storage.

A SQL Server database backup file (`tuqa13724.bak`) is included in the repository in the "db" folder.

The backup can be used to restore the database through SQL Server Management Studio (SSMS).

## Requirements

The project was developed using the following technologies and tools:

- Windows operating system.
- Visual Studio.
- ASP.NET Web Forms development support.
- .NET Framework.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).

## Running the Project

To open the project:

1. Download or clone the repository.
2. Open `tuqa13724App.sln` in Visual Studio.
3. Restore the required NuGet packages if needed.
4. Restore the database using the included `tuqa13724.bak` backup file.
5. Configure the database connection settings in `Web.config` to match the local SQL Server instance.
6. Build and run the project using Visual Studio.

**Configuration Note:** Database connection settings and email service credentials may need to be configured according to the local environment before using the corresponding features.

## Training Experience

This project was developed as part of my summer training program, providing practical experience in designing and implementing a database-driven web application.

Through this project, I applied and developed skills in:

- C# programming and backend development.
- ASP.NET Web Forms.
- SQL Server and relational databases.
- Database connectivity using ADO.NET.
- HTML, CSS, JavaScript, Bootstrap, and jQuery.
- User session management.
- CRUD operations.
- SMTP email integration.
- Application structure and code organization.
- Implementing functional requirements in a practical software project.

## Project Status

Developed as a summer training project to demonstrate the practical application of web development and database management skills.

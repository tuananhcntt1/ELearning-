# E-Learning API Solution

A robust .NET 9 API solution for managing online learning platforms. This solution provides features for course management, lesson materials, user authentication, and progress tracking.

## Summary

The E-Learning API is built with:
- .NET 9 / C# 13
- Entity Framework Core
- JWT Authentication
- Clean Architecture principles

Key features:
- User Authentication & Authorization
- Course & Category Management
- Lesson & Material Management
- File Upload (Local)
- Progress Tracking
- Password Reset

## Directory Structure

```
ELearningAPI/
├── src/
│   ├── ELearningAPI.Domain/                 # Domain entities and interfaces
│   │   ├── Common/                          # Base entities, enums
│   │   ├── Entities/                        # Domain models
│   │   └── Interfaces/                      # Repository interfaces
│   │
│   ├── ELearningAPI.Application/           # Application/business logic
│   │   ├── Common/                          # Shared utilities and helpers
│   │   ├── DTOs/                            # Data transfer objects
│   │   ├── Validators/                      # FluentValidation rules
│   │   ├── Response/                        # API response wrappers
│   │   └── Services/                        # Application service layer
│   │
│   ├── ELearningAPI.Infrastructure/        # Infrastructure layer
│   │   ├── Data/                            # DbContext, database initialization
│   │   ├── Identity/                        # ASP.NET Identity setup
│   │   ├── Repositories/                    # Repository implementations
│   │   ├── Services/                        # External services (e.g., Email, Storage)
│   │   └── Email/                           # Email templates
│   │
│   └── ELearningAPI.WebAPI/                # API layer
│       ├── Controllers/                     # API controllers
│       └── Middleware/                      # Custom middleware (e.g., error handling)
│
├── test/
│   ├── ELearningAPI.UnitTest/              # Unit tests
│   │   └── coverage.runsettings             # Test coverage configuration
│   └── ELearningAPI.IntegrationTest/       # Integration tests
│
├── Fixtures/                                # Test data and setup helpers
└── DataSeedScripts/                         # Database seed scripts
```

## Technologies

- **API Framework**: ASP.NET Core
- **ORM**: Entity Framework Core with SQL Server
- **Authentication**: JWT Bearer tokens
- **Validation**: FluentValidation
- **Caching**: FusionCache with Redis
- **Testing**: xUnit, FluentAssertions, Moq
- **Logging**: Serilog with structured logging
- **Cloud file storage**: Cloudinary
- **Documentation**: Scalar

## Testing

The solution includes both unit and integration tests:

### Unit Tests
```bash
cd test/ELearningAPI.UnitTest dotnet test
```

### Integration Tests
```bash
cd test/ELearningAPI.IntegrationTest dotnet test
```

## API Endpoints
The API provides a set of endpoints for managing courses, lessons, users, and more. Below is a summary of the main endpoints:

## API Documentation

API documentation is available at:
- Scalar UI: https://localhost:7175/scalar
- Excel sheet: https://fptsoftware362-my.sharepoint.com/:x:/r/personal/thanhtnv1_fpt_com/Documents/API%20Document.xlsx?d=wa185d8ae16c04565a9a8ba11e1911790&csf=1&web=1&e=DSFSBm<br/>

## Base URL
- Development: https://localhost:7175/
- Staging: https://api.hcm25-fr-net-01.io.vn/

---

## 👤 Public Endpoints
Accessible without authentication.

### Auth
- `POST /api/auth/register` – Register a new user
- `POST /api/auth/login` – Login with credentials
- `POST /api/auth/refresh` – Refresh authentication token
- `POST /api/auth/confirm-email/token` – Get confirm email token
- `POST /api/auth/confirm-email` – Confirm email using token
- `POST /api/auth/password/forgot` – Send forgot password link
- `POST /api/auth/password/reset` – Reset password

### Categories
- `GET /api/categories` – Get all categories
- `GET /api/categories/{id}` – Get category by ID
- `GET /api/categories/slug/{slug}` – Get category by slug

### Courses
- `GET /api/course/{id}` – Get course by ID
- `GET /api/course/slug/{slug}` – Get course by slug

---

## 👥 User Endpoints
Require user authentication (Bearer & RefreshToken).

### Auth
- `POST /api/auth/logout` – Logout using refresh token
- `POST /api/auth/password/change` – Change password

### Courses
- `GET /api/course` – Get courses (filterable)
- `POST /api/course/{id}/enroll` – Enroll in course

### Lessons
- `GET /api/lesson/id/{id}` – Get lesson by ID
- `GET /api/lesson/{slug}` – Get lesson by slug
- `POST /api/lesson/{lessonId}/complete` – Mark lesson as complete

### Lesson Materials
- `GET /api/lesson-materials/download/{id}` – Download material

### Quizzes
- `GET /api/quiz` – Get quizzes
- `GET /api/quiz/{id}` – Get quiz by ID

### Quiz Questions
- `GET /api/quizquestion` – Get quiz questions
- `GET /api/quizquestion/{id}` – Get question by ID

### Quiz Answers
- `GET /api/quizanswer` – Get answers
- `POST /api/quizanswer` – Submit answer
- `GET /api/quizanswer/{id}` – Get answer by ID

---

## 🔐 Admin Endpoints
Require administrator privileges.

### Courses
- `POST /api/course` – Create course
- `PUT /api/course/{id}` – Update course
- `DELETE /api/course/{id}` – Delete course

### Lessons
- `POST /api/lesson` – Create lesson
- `PUT /api/lesson/update/{id}` – Update lesson
- `DELETE /api/lesson/delete/{id}` – Delete lesson

### Lesson Materials
- `POST /api/lesson-materials` – Upload material
- `DELETE /api/lesson-materials/{id}` – Delete material

### Quizzes
- `POST /api/quiz` – Create quiz
- `PUT /api/quiz/{id}` – Update quiz
- `DELETE /api/quiz/{id}` – Delete quiz

### Quiz Questions
- `POST /api/quizquestion` – Create question
- `PUT /api/quizquestion/{id}` – Update question
- `DELETE /api/quizquestion/{id}` – Delete question

### Quiz Answers
- `PUT /api/quizanswer/{id}` – Update answer
- `DELETE /api/quizanswer/{id}` – Delete answer

### Sections
- `POST /api/section` – Create section
- `GET /api/section/{id}` – Get section by ID

## API Response Format

All API endpoints return a consistent response format:
```json
{
  "data": {
    // Response data here
  },
  "isSuccess": true,
  "message": "Operation completed successfully.",
  "statusCode": 200,
  "timestamp": "2025-06-07T05:54:31.834Z",
  "errors": null
}
```

### Response Fields

- `isSuccess`: Boolean indicating if the request was successful
- `message`: A human-readable message about the result
- `statusCode`: HTTP status code
- `timestamp`: UTC timestamp of the response
- `errors`: Validation errors dictionary (if any)
- `data`: Response data (for successful requests)

### Common Status Codes

- `200 OK`: Request succeeded
- `201 Created`: Resource created successfully
- `400 Bad Request`: Invalid input
- `401 Unauthorized`: Authentication required
- `403 Forbidden`: Insufficient permissions
- `404 Not Found`: Resource not found
- `500 Internal Server Error`: Server error

### Sample Responses

#### Successful Response

```json
{
  "isSuccess": true,
  "message": "Course created successfully.",
  "statusCode": 201,
  "timestamp": "2023-10-01T12:00:00Z",
  "errors": null,
  "data": {
    "courseId": 1,
    "courseName": "Introduction to C#"
  }
}
```

## Global Exception Handling

The API implements a global exception handling middleware that catches all unhandled exceptions and returns appropriate responses.

### Handled Exception Types

1. **ValidationException** (400 Bad Request)
   - Occurs when request validation fails
   - Returns detailed validation errors

2. **NotFoundException** (404 Not Found)
   - Occurs when requested resource doesn't exist
   - Returns error message with resource details

3. **BadRequestException** (400 Bad Request)
   - Occurs when request is malformed or invalid
   - Returns specific error message

4. **UnauthorizedException** (401 Unauthorized)
   - Occurs when authentication is required
   - Returns authentication-related message

5. **ForbiddenException** (403 Forbidden)
   - Occurs when user lacks required permissions
   - Returns permission-related message

6. **Unhandled Exceptions** (500 Internal Server Error)
   - All other unexpected errors
   - Returns generic error message

### Error Response Format

Error responses follow the same structure as the API repsonse.

```json
{
    "isSuccess": false,
    "message": "Error message here",
    "statusCode": 400,
    "timestamp": "2024-06-09T10:30:00Z",
    "errors": {
        "fieldName": [
            "Error message 1",
            "Error message 2"
        ]
    }
}
```

### Implementation

The exception handling is implemented using middleware that:
- Catches all unhandled exceptions
- Maps exceptions to appropriate HTTP status codes
- Formats error responses consistently
- Logs error details for debugging
- Hides sensitive error information in production

## Prerequisites

- .NET 9 SDK
- SQL Server

## Database Migration

From the root directory<br/>
```bash 
cd src/ELearningAPI.Infrastructure
```
```bash
dotnet ef migrations add MigrationName --startup-project ../ELearningAPI.WebAPI
```
```bash
dotnet ef database update --startup-project ../ELearningAPI.WebAPI
```

## Running the Application

### Development

From the root directory
```bash
cd src/ELearningAPI.WebAPI dotnet run
```

The API will be available at:
- HTTPS: https://localhost:7175
- HTTP: http://localhost:5285

### Production

https://api.hcm25-fr-net-01.io.vn/

## Branching Strategy

Follow these conventions for creating new branches:

1. Checkout from branch `dev`

2. Branch naming:<br/>
- Features: `backend/feature/[account-name]-[feature-name]`<br/>
- Bugfixes: `bugfix/[account-name]-bug-description`<br/>
- Hotfixes: `hotfix/[account-name]-issue-description`<br/>

3. Commit messages:<br/>
Use conventional prefixes for your commit messages:<br/>
`feat:` Commits that add or remove a new feature<br/>
`fix:` Commits that fix a bug introduced by a previous feat<br/>
`refactor:` Commits that restructure code without changing behavior<br/>
`chore:` Miscellaneous commits (e.g., modifying .gitignore, updating configs...)<br/>

4. Create Pull Request:<br/>
- Target branch: `dev`<br/>
- Provide description of changes<br/>
- Link related issues<br/>
- Request review from at least 1 team member.<br/>
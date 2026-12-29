# 🎬 Aflamak — Movie & TV Show Streaming Web Application

Aflamak is a media-focused web application built with **ASP.NET Core MVC**, designed to provide an organized and engaging experience for discovering films, TV shows, and episodes, with a particular focus on Arabic content and Ramadan productions.

The platform combines content discovery, bilingual search, advanced filtering, user engagement, and administrative content management into one integrated application.

## ✨ Key Features

### 🎥 1. Content Discovery & Browsing
- **Dynamic Homepage:** Explore the latest releases and top-rated content.
- **Arabic Content Sections:** Dedicated sections for Arabic films and TV shows.
- **Ramadan Productions:** A specialized browsing experience for Ramadan content.
- **Content Categorization:** Organize and discover media through categories and content types.
- **Detailed Content Pages:** Explore individual titles with comprehensive information.

**Advantages:**
- Improves content discoverability.
- Makes browsing more organized and intuitive.
- Provides dedicated access to Arabic and regional productions.

### 🔎 2. Advanced Search & Filtering
- **Bilingual Search:** Search in both Arabic and English.
- Search across actors, producers, films, and TV shows.
- Filter content by year, language, category, and content type.

**Advantages:**
- Supports users searching in different languages.
- Reduces the time needed to find specific content.
- Provides flexible discovery across a growing media catalog.

### 📺 3. TV Show & Episode Management
- Organize TV shows into multiple parts and episodes.
- Navigate between individual episodes.
- Maintain structured relationships between shows, parts, and episodes.

**Advantages:**
- Represents episodic content in a structured way.
- Makes large TV productions easier to browse and manage.
- Provides a more organized viewing-content experience.

### 👥 4. Cast & Crew Information
- Display actors and producers associated with media titles.
- Provide detailed information about cast and production contributors.
- Connect people with their related films and TV shows.

**Advantages:**
- Helps users discover content through its contributors.
- Establishes relationships between media titles and their production teams.
- Enriches individual content pages with contextual information.

### ❤️ 5. User Engagement
- Like and dislike content.
- Display like and dislike counts.
- Provide interactive feedback on media titles.

**Advantages:**
- Encourages user interaction.
- Provides engagement indicators for media content.
- Creates opportunities for future recommendation and popularity features.

### 🛡️ 6. Administrative Dashboard & Content Management
Administrators can manage the platform's core data, including:

- Actors.
- Producers.
- Films.
- TV Shows.
- Categories.
- Roles.
- Users.

**Advantages:**
- Centralizes content administration.
- Simplifies media catalog maintenance.
- Separates administrative responsibilities from regular user functionality.

### 🔐 7. Role-Based Access Control
- Role-based authorization for protected administrative functionality.
- Controlled access to management operations.
- Separation between administrative and regular user capabilities.

**Advantages:**
- Protects sensitive management operations.
- Enforces access restrictions based on assigned roles.
- Improves application security and maintainability.

## 🏗️ Architecture & Design

Aflamak follows a **Three-Tier Architecture** to separate application responsibilities:

```text
Presentation Layer
       |
       v
Business Logic Layer
       |
       v
Data Access Layer
       |
       v
    SQL Server
```

### Presentation Layer
Responsible for user interaction, MVC controllers, views, and handling incoming requests.

### Business Logic Layer
Encapsulates application operations and business rules, keeping business responsibilities separate from presentation and data access.

### Data Access Layer
Responsible for database communication and data persistence using Entity Framework Core and SQL Server.

**Architecture benefits:**
- Separation of concerns.
- Improved maintainability.
- Easier testing and debugging.
- Reduced coupling between application layers.
- Better organization as the application grows.

## 🧪 Testing & Quality Assurance

Aflamak includes a dedicated testing project using:

- **xUnit:** Unit testing framework.
- **FakeItEasy:** Mocking dependencies and isolating units under test.
- **EF Core InMemory:** Testing database-dependent behavior without requiring the actual SQL Server database.
- **AAA Pattern:** Arrange, Act, Assert for organizing test cases.

These practices help validate application behavior, isolate dependencies, and improve confidence in business logic.

## ⚙️ Technology Stack

| Area | Technologies |
|---|---|
| Language | C# |
| Framework | ASP.NET Core MVC |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Architecture | Three-Tier Architecture |
| Testing | xUnit |
| Mocking | FakeItEasy |
| Database Testing | EF Core InMemory |
| Frontend | HTML, CSS, JavaScript |
| Containerization | Docker, Docker Compose configuration |

## 📁 Project Structure

```text
Aflamak/
│
├── PresentationLayer/
│   └── MVC controllers, views, and presentation logic
│
├── BusinessLogicLayer/
│   └── Application and business logic
│
├── DataAccessLayer/
│   └── Database access and persistence
│
├── AflamakTests/
│   └── Unit tests
│
├── Dockerfile
├── docker-compose.yml
├── .dockerignore
├── .github/
│   └── workflows/
│
└── Aflamak.sln
```

## 🚀 Live Demo

Explore the application:

[**Aflamak — Live Application**](https://aflamak.runasp.net)

## 🛠️ Future Improvements

- Redis caching to improve performance and reduce repeated database queries. **(In Progress)**
- Further performance optimization for content discovery and search.
- Additional improvements to the user experience.

## 📌 Project Goals

Aflamak was developed to demonstrate practical ASP.NET Core MVC development, layered application architecture, database design, content management, authorization, bilingual search, and automated testing.

The project emphasizes writing maintainable code and building application features around real-world user and administrative requirements.

## 📄 License

MIT License.

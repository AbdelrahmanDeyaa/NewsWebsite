# News - ASP.NET Core MVC News Website

## 📰 Project Overview

News Portal is a comprehensive, modern, and fully-featured news website built with ASP.NET Core MVC. This platform serves as a complete solution for news organizations, bloggers, and media companies to publish, manage, and distribute news content efficiently. The application features a beautiful, responsive design that works seamlessly across all devices, ensuring optimal reader experience.

## 🎯Key Features

### For Readers
- **Dynamic Homepage** with featured news slider and category-based filtering
- **Advanced Search** functionality with real-time results
- **Category-based Navigation** for easy content discovery
- **Responsive Design** that works perfectly on desktop, tablet, and mobile
- **Social Sharing** integration for easy content distribution
- **Contact System** for reader engagement and feedback
- **Team Profiles** to showcase editorial staff

### For Editors & Administrators
- **Role-based Authentication** with secure access control
- **Comprehensive Admin Dashboard** with analytics and quick actions
- **News Management System** with full CRUD operations
- **Team Management** for staff profile administration
- **Contact Message Center** with read/unread status tracking
- **Category Management** for content organization
- **Featured News** selection and scheduling capabilities

## 🛠 Technical Implementation

### Architecture & Patterns
- **MVC Architecture** following industry best practices
- **Repository Pattern** for data access abstraction
- **Dependency Injection** for loose coupling and testability
- **Service Layer** for business logic separation
- **View Models** for optimized data presentation

### Database & ORM
- **Entity Framework Core** with Code-First approach
- **SQL Server** database with optimized relationships
- **Automatic Migrations** for schema management
- **Seed Data** for initial setup and testing

### Security & Performance
- **ASP.NET Core Identity** for user management and authentication
- **Role-based Authorization** (Admin, Editor, User)
- **Input Validation** and sanitization
- **XSS Protection** and CSRF tokens
- **Optimized Queries** with proper indexing
- **Lazy Loading** for images and content. content

## 🚀 Quick Setup

### Prerequisites
- .NET 6.0 SDK or later
- SQL Server (LocalDB, Express, or full version)
- Visual Studio 2022 or Visual Studio Code

### Installation Steps

1. **Clone the Repository** 
```bash 
git clone https://github.com/AbdelrahmanDeyaa/NewsWebsite.git 
cd NewsWebsite
```

2. **Database Setup** 
```bash 
# Update connection string in appsettings.json if needed 
# Then run the following commands: 
dotnet ef database update 
```

3. **Run the Application** 
```bash 
dotnet run 
``` 
Or press F5 in Visual Studio

4. **Access the Application** 
-Main Website: `https://localhost:7006` 
- Admin Dashboard: Use credentials below

### Default Admin Accounts
- **Administrator**: 
- Email: `admin@news.com` 
- Password: `Admin123!`
- **Editor**: 
- Email: `editor@news.com` 
- Password: `Editor123!`

## 📊 Database Migrations

The project uses Entity Framework Core Code-First migrations. To update the database:

```bash
# Create a new migration (if you make model changes)
dotnet ef migrations add YourMigrationName

# Apply migrations to database
dotnet ef database update

# Remove last migration (if needed)
dotnet ef migrations remove
```

The initial migration includes:
- User authentication system with roles
- News articles with categories and authors
-Team member profiles
- Contact message system
- Sample data for immediate testing

## 🌟Design & User Experience

### Modern Design Principles
- **Clean, Minimalist Interface** focused on content
- **Consistent Color Scheme** with primary blue accent
- **Typography Hierarchy** using Inter and Playfair Display fonts
- **Smooth animations** and hover effects
- **Intuitive Navigation** with clear visual cues

### Responsive Features
- **Mobile-First Approach** ensuring mobile compatibility
- **Flexible Grid System** that adapts to screen size
- **Touch-Friendly Interface** with appropriate button sizes
- **Optimized Images** with lazy loading
- **Fast Loading Times** with efficient asset delivery

### Accessibility
- **WCAG Compliant** color contrast ratios
- **Keyboard Navigation** support
- **Screen Reader** friendly markup
- **Focus Indicators** for interactive elements
- **Semantic HTML** structure

## 🔧 Customization

### Adding New Features
1. Create Model in `Models/` directory
2. Add DbSet to `ApplicationDbContext`
3. Create Repository interface and implementation
4. Implement Service layer with business logic
5. Create Controller with actions
6. Develop Views with responsive design

### Theming
The application uses Bootstrap 5 with custom CSS variables for easy theming. Modify the CSS custom properties in `site.css` to change the color scheme and styling.

### Content Management
- News articles support rich text content
- Image optimization and responsive handling
- Category-based organization
- Featured content promotion
- Scheduled publishing capabilities

## 📈 Performance Optimization

- **Entity Framework Optimization** with eager loading
- **Image Compression** and responsive sizing
- **Minified Assets** for faster loading
- **Efficient Caching** strategies
- **Database Indexing** on frequently queried fields
- **Lazy Loading** for non-critical content

## 🔒 Security Features

- **Password Hashing** with ASP.NET Core Identity
- **Role-based Access Control** (RBAC)
- **Anti-forgery Tokens** on all forms
- **Input Validation** on client and server side
- **SQL Injection Prevention** with parameterized queries
- **XSS Protection** through output encoding

## 🤝 Contributing

We welcome contributions! Please feel free to submit pull requests, report bugs, or suggest new features.

### Development Workflow
1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📞 Support & Contact

### Project Maintainer
**Abdelrahman Deyaa**  
📧 Email: Abdelrahman.Deyaa@hotmail.com
📱 Phone: +20 01013704709  
💼 LinkedIn: [linkedin.com/in/abdelrahman-deyaa](https://linkedin.com/in/abdelrahman-deyaa)

### Technical Support
For technical issues or questions about implementation, please open an issue on GitHub or contact the maintainer directly.

## 🎨 Design & Development

This project was designed and developed with attention to detail, focusing on creating an excellent user experience while maintaining code quality and scalability. The design follows modern web standards and incorporates best practices for both frontend and backend development.

### Design Philosophy
- **User-Centered Design** prioritizing reader experience
- **Performance-First Approach** ensuring fast loading times
- **Maintainable Codebase** with clear separation of concerns
- **Scalable Architecture** supporting future growth

---

**⭐ If you find this project useful, please give it a star on GitHub!**

---

*Built with ❤️ using ASP.NET Core MVC, Bootstrap 5, and modern web technologies.*
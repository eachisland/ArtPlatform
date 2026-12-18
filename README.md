# ArtPlatform
A web-based platform for sharing and discovering visual art that combines artist portfolios with multi-criteria search by color and mood, personalized recommendations, and real-time private messaging.

## Key Features

- **Role-Based Access Control (RBAC):** Guest, Registered User / Artist, and Administrator (Moderator).
- **Artist Portfolios & Galleries:** Full CRUD support for artworks with metadata (category, dominant color, mood) and featured portfolio highlights.
- **Multi-Criteria Search & Filtering:** Standard search by title/author combined with **Color Search** (by dominant color) and **Moodlet** (by emotional atmosphere).
- **Personalization:** Dynamic **Art of the Day** and **Recommended for you** sections powered by user preferences, likes, and view counts.
- **Social Features:** Asynchronous likes, unique view tracking, personal collections, and content reporting for moderation.
- **Real-Time Private Chats:** One-on-one messaging powered by SignalR with persistent chat history and read status tracking.
- **Email Notifications:** Automated account confirmation, password recovery, and system notifications via SendGrid (SMTP).
- **Admin Panel:** Content moderation, report handling, category and *Moodlet* management, and user account suspension.

## Tech Stack

- **Backend:** C#, ASP.NET Core Razor Pages (.NET 10)
- **Frontend:** HTML5, CSS3, Vanilla JavaScript (Fetch API)
- **Database & ORM:** Microsoft SQL Server, Entity Framework Core (Code First)
- **Real-Time Communication:** ASP.NET Core SignalR (WebSockets)
- **Media Storage & Delivery:** Cloudinary API (optimization, compression, and CDN)
- **Email Service:** SendGrid (SMTP)
- **Testing & CI/CD:** Unit tests (≥ 65% coverage), GitHub Actions

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Microsoft SQL Server (or LocalDB)
- **Cloudinary** and **SendGrid (SMTP)** accounts/API keys

### Local Setup
1. Clone the repository:
   ```bash
   git clone [https://github.com/](https://github.com/)<your-username>/<repo-name>.git
   cd <repo-name>
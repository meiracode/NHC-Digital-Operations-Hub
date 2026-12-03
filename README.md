
NHC Digital Operations Hub

A full-stack website auditing and digital operations application designed to streamline website maintenance, identify potential issues, and improve the e-commerce customer experience.

Overview

The NHC Digital Operations Hub is an independently developed proof of concept designed for Natural Healthy Concepts (NHC).

The application automates common website quality assurance tasks and consolidates findings into a centralized, user-friendly dashboard. Its purpose is to reduce manual website auditing, identify maintenance opportunities, and support more efficient digital operations.

Business Objectives

- Reduce time spent manually reviewing website content.
- Identify broken links that could disrupt the customer experience.
- Improve website content quality and consistency.
- Identify potential accessibility and SEO concerns.
- Provide actionable recommendations for website maintenance.
- Establish a foundation for future e-commerce automation.

Current Features

| Feature | Description |
| Website Availability | Monitors HTTP response codes and request failures. |
| Response Time Monitoring | Measures the duration of HTTP requests. |
| Broken Link Detection | Identifies internal links returning HTTP 404 or 410 errors. |
| SEO Auditing | Detects missing page titles and meta descriptions. |
| Accessibility Auditing | Identifies missing image alt attributes and potential heading hierarchy issues. |
| Spelling Detection | Identifies potential misspellings using a targeted dictionary. |
| Issue Prioritization | Classifies findings by high, medium, and low priority. |
| Interactive Dashboard | Displays audit metrics, visualizations, and detailed findings. |
| Search and Filtering | Filters findings by category, priority, or keyword. |
| Report Export | Generates downloadable CSV reports containing findings and recommended actions. 

## To run locally 
cd ~/Desktop/NHC-Digital-Operations-Hub/Backend
dotnet run --no-launch-profile --urls http://localhost:5031

- Open another terminal

cd ~/Desktop/NHC-Digital-Operations-Hub/frontend
npm run dev

In browser: http://localhost:5173

## Technology Stack

Frontend:

- React
- TypeScript
- Vite
- CSS
- Recharts
- Lucide React

Backend:

- C#
- .NET 10
- ASP.NET Core Web API
- AngleSharp
- HttpClient

Development Tools

- Visual Studio Code
- Git
- GitHub
- npm

System Architecture

The application uses a lightweight client-server architecture that does not require a database or external paid services.

## Project Structure

```text
NHC-Digital-Operations-Hub/
│
├── Backend/
│   ├── Controllers/
│   │   └── ScanController.cs
│   ├── Models/
│   │   ├── AuditIssue.cs
│   │   └── AuditResult.cs
│   ├── Services/
│   │   └── WebsiteScanner.cs
│   ├── wwwroot/
│   │   └── test-page.html
│   ├── Program.cs
│   └── Backend.csproj
│
├── frontend/
│   ├── src/
│   │   ├── App.tsx
│   │   ├── App.css
│   │   ├── index.css
│   │   └── types.ts
│   ├── package.json
│   └── vite.config.ts
│
├── .gitignore
└── README.md
```

## GETTING STARTED

### 1. Clone the Repository

```bash
git clone YOUR_REPOSITORY_URL
cd NHC-Digital-Operations-Hub
```

### 2. Start the Backend

```bash
cd Backend
dotnet restore
dotnet run --no-launch-profile --urls http://localhost:5031
```

The backend will be available at:

http://localhost:5031

### 3. Start the Frontend

Open a separate terminal from the project root:

```bash
cd frontend
npm install
npm run dev
```

Open the dashboard at:

http://localhost:5173

### 4. Run a Website Audit

1. Open the dashboard.
2. Select **Run Website Audit**.
3. Review the generated findings.
4. Filter issues by category or priority.
5. Expand individual findings to view affected elements.
6. Export the audit results as a CSV report.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/scan/health` | Verifies backend availability. |
| GET | `/api/scan/test` | Executes an audit against the local test storefront. |

## Testing and Validation

The application includes a controlled test webpage containing intentionally introduced website defects.

The initial scanner successfully detected all seven expected findings:

- One broken internal link.
- Two SEO issues.
- Two accessibility findings.
- Two potential spelling errors.

These findings are generated through actual HTTP requests and HTML analysis rather than hardcoded dashboard data.

## Responsible Website Monitoring

The application is designed to perform limited, non-invasive website audits.

- Requests are spaced apart to minimize server load.
- Internal link requests are limited per scan.
- Restricted and rate-limited requests are distinguished from broken links.
- No customer information is collected.
- No administrative credentials are required for the current proof of concept.
- No modifications are made to live websites.

The current version operates against a controlled local test storefront. Automated monitoring of NHC's live website requires appropriate authorization.

Automated findings are intended to support manual review and do not constitute a comprehensive accessibility or SEO certification.

## Project Status

**Version 1.0 — Functional Proof of Concept**

Currently running in a local development environment with a working scanning engine, interactive dashboard, and report export functionality.

## Needed to use this live

Written authorization for automated public website scanning (to enable live website auditing), 
approved website URLs and domains (to define scanning coverage), 
approved request frequency and rate limits (to avoid interfering with website operations)

## Author

Meira Barlow

B.S. Computer Science — Software Systems  
Minor in Business Administration  
University of Tennessee at Chattanooga

Developed as an initiative to explore opportunities for software development, website maintenance, e-commerce automation, and digital operations.

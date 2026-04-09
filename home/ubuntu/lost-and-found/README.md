# Lost and Found System

This is a simple Lost and Found system with a C# (.NET Minimal API) backend and a pure HTML, CSS, and JavaScript frontend.

## System Overview

The system has two types of users:

*   **Student (No Login Required):** Can submit lost item reports.
*   **Admin (Login Required):** Can log in, view all submitted items, and delete items.

## Features

### Backend (C# .NET Minimal API)

*   **In-memory storage:** Uses `List<Item>` to store lost items. Data resets on server restart.
*   **Static File Serving:** Serves frontend files from the `wwwroot` directory.
*   **Item Status:** Each item now includes a `Status` field (defaulting to "Pending"), which can be updated to "Found" by an admin.
*   **Endpoints:**
    *   `POST /lost`: Add a new lost item.
    *   `GET /lost`: Retrieve all lost items.
    *   `DELETE /lost/{id}`: Delete a specific lost item (admin only).
    *   `PUT /lost/{id}/status`: Update the status of a specific lost item (admin only).
    *   `POST /login`: Authenticate admin users.

### Frontend (HTML, CSS, JavaScript)

*   **`index.html` (Student Page):** Contains a form for students to report lost items.
*   **`admin.html` (Admin Login Page):** Provides a login form for administrators.
*   **`dashboard.html` (Admin Dashboard):** Displays all lost items in a table, including their status. Admins can mark items as "Found" or "Pending" and delete items.

## Admin Credentials

*   **Username:** `admin`
*   **Password:** `1234`

## How to Run the Application

### 1. Start the Backend

Navigate to the `Backend` directory and run the .NET application:

```bash
cd /home/ubuntu/lost-and-found/Backend
dotnet run
```

The backend will start on `http://localhost:5000` and serve the frontend files.

### 2. Access the Frontend

Once the backend is running, open your web browser and navigate to:

*   **Student Page:** `http://localhost:5000/` (or `http://localhost:5000/index.html`)
*   **Admin Login Page:** `http://localhost:5000/admin.html`

**Note:** Ensure the backend is running before accessing the frontend pages.

## Project Structure

```
lost-and-found/
├── Backend/                 # C# .NET Minimal API project
│   ├── Backend.csproj
│   ├── Program.cs           # Contains all backend logic and endpoints
│   ├── wwwroot/             # Frontend static files
│   │   ├── index.html       # Student page to report lost items
│   │   ├── admin.html       # Admin login page
│   │   └── dashboard.html   # Admin dashboard to view/delete items
│   └── ... (other .NET files)
└── README.md                # This file
```

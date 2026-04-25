# Real Estate MVC Application

## Overview

This is a role-based web application that allows property owners to list properties, renters to search and request bookings, and admins to manage and moderate listings. The system simulates a real-world rental workflow including approvals, status tracking, and property discovery with map integration.

---

## Tech Stack & Usage

* **ASP.NET Core MVC**
  Used to structure the application using Model-View-Controller architecture for clean separation of concerns (Controllers handle logic, Views handle UI, Models represent data).

* **Entity Framework Core**
  Used for database operations with Code-First approach. Migrations are used to create and update the database schema.

* **SQL Server**
  Used as the relational database to store users, properties, bookings, and images.

* **Bootstrap**
  Used for responsive UI design, layouts, cards, dashboards, and forms.

* **Leaflet.js (OpenStreetMap)**
  Used to display property locations on an interactive map using latitude and longitude.

---

## Key Features

* Role-based authentication (Admin, Owner, Renter)
* Owners can add, edit, delete properties with images
* Renters can search properties and send booking requests
* Booking system with status (Pending, Confirmed, Rejected)
* Admin dashboard to approve, deactivate, and flag properties
* Property filtering (location, price, type, bedrooms)
* Map integration for property discovery

---

## How to Run the Project

1. Clone the repository:
   git clone https://github.com/Joyal-Wiz/Real-Estate-MVC.git

2. Open the project in Visual Studio

3. Configure the database:
   Update the connection string in appsettings.json if required

4. Apply migrations to create the database:
   Update-Database

5. Run the application

---

## Notes

* Images are uploaded and stored in: wwwroot/images
* Ensure SQL Server is running before applying migrations
* Default roles: Admin, Owner, Renter

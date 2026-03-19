# McD Order Bot System

# Overview
This is a prototype system simulating McDonald's automated cooking bots.

Features:
- Normal & VIP order queue
- VIP priority handling
- Multiple bots processing orders
- Real-time simulation (10 seconds per order)
- In-memory processing (no database)

---

# How to Run

### 1. Install .NET

### 2. Run Project
Open solution in Visual Studio 2022

Press: F5

---

# Design Decisions

- Used ASP.NET Core MVC
- In-memory queue for simplicity
- VIP orders inserted before normal orders
- Each bot runs independently using async loop

---

# Notes

- No database (as per requirement)
- Prototype only
- Timer handled on frontend

---

# Author
Chew Tzi Xian

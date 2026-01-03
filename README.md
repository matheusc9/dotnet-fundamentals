# Balta – .NET Developer Fundamentals Project

This project was developed as the **final assignment of the ".NET Developer Fundamentals" career** from the [balta.io](https://balta.io) platform.
Its goal is to apply, in practice, the main concepts learned throughout the course using **C# and .NET 10**, focusing on clean domain modeling and good project organization.

---

## 📌 Overview

**Balta** is a **console application** that demonstrates a **Domain-Driven Design (DDD)-inspired approach** to modeling an educational domain, including:

- Courses
- Career tracks
- Ordered career items
- Students
- Subscriptions and a simple payment flow

The project emphasizes **domain clarity**, separation of responsibilities, and organization by **contexts**, making it a solid educational example and a good base for future extensions.

---

## 🧠 Applied Concepts

- Domain modeling
- Entities and object composition
- Context separation (Bounded Contexts)
- Domain notifications
- Simple layered organization
- Console application as a domain runner/demo

---

## 🗂️ Project Structure

```
├── Project
|
├── ContentContext/
│
├── NotificationContext/
|
├── SharedContext/
|
├── SubscriptionContext/
│
└── Program.cs
```

---

## ✨ Demonstrated Features

- Domain models for **Courses**, **Modules**, and **Careers**
- Association between careers and courses through `CareerItem`
- Ordering logic for career items
- Lightweight `Notifiable` mechanism for collecting domain messages.
- Minimal subscription lifecycle demonstration.

---

## 🛠️ Tech Stack

- **.NET 10**
- **C# 14**
- Console Application

---

## ▶️ How to Run

Make sure you have the **.NET 10 SDK** installed.

From the project root, run:

```
dotnet restore
dotnet build
dotnet run
```

The application will seed sample data and print careers and their ordered items to the console.

---

## 🚀 Suggested Next Steps

- Add **unit tests** for domain rules
- Improve and expand **domain validations and notifications**
- Implement additional subscription providers
- Mock payment gateways
- Evolve the project into a **Web API** or web application

---

## 🎓 Educational Context

This project is part of the **.NET Developer Fundamentals** career on **balta.io**, built with a strong focus on learning, domain modeling, and clean code practices.

---

## 👤 Author

Developed by **Matheus Camargo**  
.NET Developer Fundamentals student – balta.io

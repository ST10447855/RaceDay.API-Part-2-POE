# RaceDay Web API (POE Part 2)

## Overview
The RaceDay Web API is built with ASP.NET Core and Entity Framework Core, featuring 7 core entities (User, ParticipantProfile, EventType, Event, Category, Enrolment, Result).

## CI/CD & Testing
- **Unit Tests:** xUnit test suites covering controllers (`EventsController`, `EnrolmentsController`).
- **CI/CD Pipeline:** Automated GitHub Actions workflow (`.github/workflows/ci-cd.yml`) that builds and runs unit tests on every push.

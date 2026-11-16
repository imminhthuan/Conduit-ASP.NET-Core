    # Conduit – ASP.NET Core Web API

## About This Project

This repository is based on the open-source [ASP.NET Core RealWorld Example App](https://github.com/realworld-apps/aspnetcore-realworld-example-app).

I use this project as a learning and practice environment to improve my Backend development skills with C# and ASP.NET Core.

The project provides an opportunity to explore a real-world backend application, understand its architecture, and practice working with RESTful APIs, authentication, database operations, and software development patterns.

**Please note:** This project is based on an existing open-source implementation. The original project and its authors are credited below.

## Original Project

- **Source repository:** [ASP.NET Core RealWorld Example App](https://github.com/realworld-apps/aspnetcore-realworld-example-app)
- **API specification:** [RealWorld](https://github.com/gothinkster/realworld)
- **License:** MIT

## Technologies & Architecture

This codebase demonstrates a backend application built with ASP.NET Core and feature-oriented vertical slices.

Main technologies and patterns include:

- **C# / ASP.NET Core** – Backend Web API development.
- **Entity Framework Core** – Database access and management.
- **SQLite / SQL Server** – Database support.
- **CQRS and Mediator** – Request handling and application logic.
- **Mapperly** – Compile-time object mapping.
- **FluentValidation** – Request validation.
- **JWT Authentication** – Authentication using JSON Web Tokens.
- **Swagger / Swashbuckle** – API documentation.
- **Docker** – Containerization and application deployment.
- **Vertical Slice Architecture** – Organizing code by features.

## Learning Objectives

Through this project, I focus on:

- Understanding ASP.NET Core Web API architecture.
- Exploring RESTful API design and CRUD operations.
- Learning authentication and authorization with JWT.
- Working with Entity Framework Core and relational databases.
- Understanding CQRS, Mediator, and Vertical Slice Architecture.
- Practicing API testing, debugging, and code maintenance.

---

## Original Project Documentation

The following sections retain the original project's technical documentation and setup instructions.

## How It Works

This project uses ASP.NET Core with:

- CQRS and source-generated [Mediator](https://github.com/martinothamar/Mediator).
- [Mapperly](https://mapperly.riok.app/) for compile-time object mapping.
- [FluentValidation](https://github.com/FluentValidation/FluentValidation).
- Feature folders and vertical slices.
- [Entity Framework Core](https://learn.microsoft.com/ef/core/) with SQLite for local/demo use. The application also includes SQL Server support.
- Built-in Swagger via [Swashbuckle.AspNetCore](https://github.com/domaindrivendev/Swashbuckle.AspNetCore).
- [Bullseye](https://github.com/adamralph/bullseye) for building.
- JWT authentication using [ASP.NET Core JWT Bearer Authentication](https://learn.microsoft.com/aspnet/core/security/authentication/jwt).
- [CSharpier](https://csharpier.com/) for formatting.
- `.editorconfig` to enforce usage patterns.

The basic architecture is based on this reference architecture: [ContosoUniversityCore](https://github.com/jbogard/ContosoUniversityCore).

## Getting Started

Install the .NET SDK pinned in [`global.json`](global.json), currently `10.0.302`.

The main validation target formats the repository, builds the solution in Release mode, and runs the integration tests:

```sh
dotnet run --project build/build.csproj -- test
```

To format without building:

```sh
dotnet run --project build/build.csproj -- format
```

The full CI-equivalent build, test, and publish pipeline is:

```sh
dotnet run --project build/build.csproj
```

See [`AGENTS.md`](AGENTS.md) for repository layout, development conventions, and complete validation guidance.

## Docker Build

There is a `Makefile` for macOS and Linux:

- `make build` executes `docker compose build`.
- `make run` executes `docker compose up`.

The above might work for Docker on Windows.

## Local Building

The build is a C# project:

```sh
dotnet run --project build/build.csproj -- test
```

## Local API

Run the API with:

```sh
make run-local
```

Swagger is available at:

```text
http://localhost:5000/swagger
```

## RealWorld API Specification Tests

The official [RealWorld API specification](https://github.com/realworld-apps/realworld) test collections ([Hurl](https://hurl.dev) and [Bruno](https://www.usebruno.com)) run against this implementation.

The specification repository is included as the `realworld` Git submodule:

- `make submodule` fetches the specification using `git submodule update --init realworld`.
- `make test-hurl-with-managed-server` starts the API on a fresh SQLite database, runs the Hurl suite, and shuts it down (requires [Hurl](https://hurl.dev)).
- `make test-bruno-with-managed-server` does the same with the Bruno collection (requires [Bun](https://bun.sh)).
- `make test-hurl` / `make test-bruno` run the suites against an already running server (`make run-local`).

Both suites run in CI via the "RealWorld API Tests" workflow.

All endpoints are rooted under `/api` as the specification requires. The prefix can be changed through the `ApiPrefix` configuration key (appsettings or an environment variable).

## GitHub Actions Build

![Build and Test](https://github.com/gothinkster/aspnetcore-realworld-example-app/workflows/Build%20and%20Test/badge.svg)

---

## License

This project retains the original MIT License and copyright notice.

See the [LICENSE](LICENSE) file for details.

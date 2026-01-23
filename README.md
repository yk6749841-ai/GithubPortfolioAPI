# GitHub Portfolio API

This project is a .NET Core Web API that allows you to fetch and search your GitHub repositories. It's designed to be a backend for a personal portfolio website or any application that needs to display your GitHub projects.

## Getting Started

To get a local copy up and running follow these simple steps.

### Prerequisites

*   [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   A GitHub account
*   A GitHub Personal Access Token (PAT) with `repo` scope.

### Installation


1.  Navigate to the project directory
    ```sh
    cd GitHubPortfolioAPI
    ```
2.  Restore the .NET packages
    ```sh
    dotnet restore
    ```

### Configuration

1.  Open `appsettings.json` and add your GitHub username and Personal Access Token (PAT).

    ```json
    {
      "GitHub": {
        "Username": "your-github-username",
        "Token": "your-github-pat"
      }
    }
    ```

2.  For development, you can use `appsettings.Development.json` to override the settings in `appsettings.json`.

### Usage

1.  Run the application
    ```sh
    dotnet run
    ```
2.  The API will be available at `https://localhost:5001`.

## API Endpoints

### GetPortfolio

This endpoint retrieves all public repositories for the configured GitHub username.

*   **URL:** `/api/Portfolio/GetPortfolio`
*   **Method:** `GET`
*   **Success Response:**
    *   **Code:** 200 OK
    *   **Content:** A JSON array of repository objects.
*   **Error Response:**
    *   **Code:** 400 Bad Request
    *   **Content:** `{"error": "Error message"}`

### SearchRepositories

This endpoint allows you to search for repositories based on different criteria.

*   **URL:** `/api/Portfolio/SearchRepositories`
*   **Method:** `GET`
*   **Query Parameters:**
    *   `repoName` (optional): Filter by repository name.
    *   `languages` (optional): Filter by programming languages.
    *   `username` (optional): The GitHub username to search in. Defaults to the one in `appsettings.json`.
*   **Success Response:**
    *   **Code:** 200 OK
    *   **Content:** A JSON array of repository objects that match the search criteria.
*   **Error Response:**
    *   **Code:** 400 Bad Request
    *   **Content:** `{"error": "Error message"}`

## Built With

*   [.NET 8.0](https://dotnet.microsoft.com/en-us/)
*   [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/?view=aspnetcore-6.0)

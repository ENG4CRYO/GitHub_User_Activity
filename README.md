# GitHub User Activity CLI

A simple CLI tool to fetch and display the latest public activity of any GitHub user using the GitHub Events API.

## 🚀 Description

This command-line application takes a GitHub username as input, fetches their latest public events via GitHub's API, and displays the activity in a human-readable format like:

```
- Pushed 3 commits to octocat/Hello-World
- Starred octocat/Hello-World
- Opened a new issue in octocat/Hello-World
```

## 📦 Features

- Fetches real-time public activity from GitHub
- Supports multiple event types: Push, Watch, Issues, Fork, etc.
- Clear and readable CLI output
- Graceful handling of errors (user not found, rate limiting, etc.)

## ⚙️ Requirements

- [.NET 6 SDK or later](https://dotnet.microsoft.com/)
- Internet connection
- (Optional) GitHub token if exceeding the unauthenticated rate limit

## 🛠️ Setup & Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/ENG4CRYO/GitHub_User_Activity.git
   cd GitHub_User_Activity
   ```

2. Open the project in Visual Studio or VS Code.

3. Build the project:
   ```bash
   dotnet build
   ```

## ▶️ Usage

```bash
dotnet run github-activity <username>

```

### Example

```bash
dotnet run github-activity <kamranahmedse>
```

### Output

```
- Pushed 3 commits to kamranahmedse/developer-roadmap
- Opened a new issue in kamranahmedse/developer-roadmap
- Starred kamranahmedse/developer-roadmap
```

## ⚠️ Error Handling

| Scenario              | Output                              |
|-----------------------|-------------------------------------|
| No username provided  | Usage: github-activity <username>   |
| Invalid username      | User not found                      |
| Rate limit exceeded   | Rate limit exceeded                 |
| Other errors          | Generic message with status code    |

## 🧩 Code Structure

- `Program.cs`: Main entry point
- Uses `HttpClient` to call:
  ```
  https://api.github.com/users/{username}/events
  ```
- Adds `User-Agent` header (required by GitHub)
- Deserializes JSON with `System.Text.Json`
- Handles events using `switch-case`:
  - PushEvent
  - WatchEvent
  - IssuesEvent
  - Others as fallback

### Sample Classes

```csharp
public class GitHubEvent {
    public string Type { get; set; }
    public Repo Repo { get; set; }
    public Payload Payload { get; set; }
}

public class Repo {
    public string Name { get; set; }
}

public class Payload {
    public List<Commit> Commits { get; set; }
}

public class Commit {
    public string Message { get; set; }
}
```

## 🧪 Testing

- Valid username: `dotnet run octocat`
- Invalid username: `dotnet run this_user_does_not_exist_123`
- No arguments: `dotnet run`

## 🌟 Possible Improvements

- Filter by event type (e.g., `--type push`)
- Add output formats: JSON, table, CSV
- Pagination for more than 30 events
- GitHub API token authentication
- Caching to reduce API calls

## 📄 License

This project is open-source and free to use under the [MIT License](LICENSE).

## 👨‍💻 Author

Developed by [ENG4CRYO](https://github.com/ENG4CRYO)  
Inspired by the [roadmap.sh GitHub CLI Projects](https://roadmap.sh/projects/github-user-activity)

## 📬 Contributions

Pull requests and issues are welcome! Feel free to fork and build on top of this.

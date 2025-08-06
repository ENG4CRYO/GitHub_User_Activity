using GitHub_User_Activity.Model;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.AccessControl;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using GitHub_User_Activity.Utility;

namespace GitHub_User_Activity
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            ConsoleMessage.PrintWelcomeMessage("Welcome to GitHub User Activity Tracker!");
            ConsoleMessage.PrintInfoMessage("Type <help> for information");
            while (true)
            {
                ConsoleMessage.PrintInfoMessage("Enter command :");
                string command = Console.ReadLine();    
                if (string.IsNullOrEmpty(command))
                {
                    ConsoleMessage.PrintErrorMessage("Command cannot be empty. Please enter a valid command.");
                    continue;
                }
                if (command.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    ConsoleMessage.PrintInfoMessage("Exiting the program. Goodbye!");
                    break;
                }
                else if (command.Equals("help", StringComparison.OrdinalIgnoreCase))
                {
                    ConsoleMessage.PrintHelp();
                    continue;
                }
                else if (command.StartsWith("github-activity ", StringComparison.OrdinalIgnoreCase))
                {

                    string username = command.Substring("github-activity ".Length).Trim();
                    if (!string.IsNullOrEmpty(username))
                    {
                        ConsoleMessage.PrintInfoMessage($"Fetching activity for user: {username}");
                        HttpClient client = new HttpClient();

                        var events = await GetUserActivity(client, username);   


                        if (events == null || !events.Any())
                        {
                            ConsoleMessage.PrintErrorMessage($"No activity found for user {username}.");
                            continue;
                        }
                        ConsoleMessage.PrintInfoMessage($"Latest activity for user {username}:");

                        foreach (var ev in events)
                        {
                            switch (ev.Type)
                            {
                                case "PushEvent":
                                    Console.WriteLine($"- Pushed {ev.Payload.Commits.Count} commits to {ev.Repo.Name}");
                                    break;
                                case "WatchEvent":
                                    Console.WriteLine($"- Starred {ev.Repo.Name}");
                                    break;
                                case "IssuesEvent":
                                    Console.WriteLine($"- Opened a new issue in {ev.Repo.Name}");
                                    break;
                                default:
                                    break;
                            }
                        }



                        Console.WriteLine($"Activity for {username} fetched successfully.");
                    }
                    else
                    {
                        ConsoleMessage.PrintErrorMessage("Please provide a valid GitHub username.");
                    }
                }
                else
                {
                    ConsoleMessage.PrintErrorMessage("Invalid Command, Type \"github-activity <username> \"to get started");
                }

  
            }
        }


        public static async Task<List<GitHubEvent>> GetUserActivity(HttpClient client, string username)
        {

            string url = $"https://api.github.com/users/{username}/events";
            client.DefaultRequestHeaders.UserAgent.ParseAdd("User-Activity");


            HttpResponseMessage response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error fetching data for user {username}: {response.ReasonPhrase}");
                return null;
            }


            string responseData = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrEmpty(responseData))
            {
                Console.WriteLine($"No activity found for user {username}.");
                return null;
            }
            List<GitHubEvent> events = JsonSerializer.Deserialize<List<GitHubEvent>>(responseData);

            return events;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GitHub_User_Activity.Model
{
    public class GitHubEvent
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("repo")]
        public Repo Repo { get; set; }

        [JsonPropertyName("payload")]
        public Payload Payload { get; set; }
    }
}

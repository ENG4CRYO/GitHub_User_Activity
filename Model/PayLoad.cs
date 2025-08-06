using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GitHub_User_Activity.Model
{
    public class Payload
    {
        [JsonPropertyName("commits")]
        public List<Commit> Commits { get; set; }
    }
}

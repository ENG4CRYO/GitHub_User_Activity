using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GitHub_User_Activity.Model
{
    public class Commit
    {
        [JsonPropertyName("message")]
        public string Message { get; set; }
    }
}

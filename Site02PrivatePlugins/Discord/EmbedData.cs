using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Exiled.API.Features;

namespace Site02.DiscordSender
{
    public class Embed
    {
        public string title { get; set; }
        public string timestamp { get; set; }
        public int color { get; set; }
        public string description { get; set; }
        public List<Field> fields { get; set; }
        public Footer footer { get; set; }
    }
    public class Field
    {
        public string name { get; set; }
        public string value { get; set; }
        public bool inline { get; set; }
    }
    public class Footer
    {
        public string text { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Text;

namespace ConfigurationJSON
{
    public class Settings
    {
        public SizeSettings Size { get; set; } = new();
        public string Color { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class SizeSettings
    {
        public double Height { get; set; }
        public double Width { get; set; }
    }
}

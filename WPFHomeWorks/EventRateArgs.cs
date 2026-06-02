using System;
using System.Collections.Generic;
using System.Text;

namespace WPFHomeWorks
{
    class EventRateArgs : EventArgs
    {
        public decimal UsdRate { get; init; }
        public decimal EurRate { get; init; }
        public decimal DkkRate { get; init; }
        public DateTime DateTime { get; init; }
    }
}

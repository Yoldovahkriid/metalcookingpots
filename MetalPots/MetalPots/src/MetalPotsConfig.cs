using System;
using System.Collections.Generic;
using System.Text;

namespace MetalPots.src
{
    public class MetalPotsConfig
    {
        public string version { get; private set; } = "1.0.0";
        public bool EnableMetalCans = true;
        public bool EnableMetalPots = true;
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Model
{
    public abstract class EnvironmentalEvent
    {
        public abstract  int Weight { get; }
        public abstract  void Execute(Grid g); 
    }
}

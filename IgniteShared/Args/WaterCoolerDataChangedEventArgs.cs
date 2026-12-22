using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgniteShared.Args
{
    public class WaterCoolerDataChangedEventArgs : EventArgs
    {
        public double Pressure { get; set; }
        public double Temprature { get; set; }
        public double Velocity { get; set; }
    }
}

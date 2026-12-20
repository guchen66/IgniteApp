using IgniteApp.Shell.Peripheral.Models;
using System;

namespace IgniteApp.Shell.Peripheral.Args
{
    public class ElectricityArgs : EventArgs
    {
        public ElectricityModel ElectricityModel { get; set; }

        public ElectricityArgs(ElectricityModel electricityModel)
        {
            ElectricityModel = electricityModel;
        }
    }
}
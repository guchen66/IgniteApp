using IgniteApp.Shell.Home.ViewModels;
using IgniteApp.Shell.Peripheral.ViewModels;
using IgniteApp.Shell.Monitor.ViewModels;
using IgniteApp.Shell.ProcessParame.ViewModels;
using IgniteApp.Shell.Recipe.ViewModels;
using IgniteApp.Shell.Set.ViewModels;
using Stylet;
using System;
using System.Collections.Concurrent;
using System.Reflection;

namespace IgniteApp.Interfaces
{
    public interface IViewFactory
    {
        #region--主页--

        DefaultViewModel DefaultViewModel();

        #endregion

        #region--用户--

        UserInfoViewModel UserInfoViewModel();

        #endregion

        #region--设置--

        SetViewModel SetViewModel();

        ProcessViewModel ProcessViewModel();

        AxisArgsViewModel AxisArgsViewModel();

        SystemSetViewModel SystemSetViewModel();

        HardawreSetViewModel HardawreSetViewModel();
        #endregion

        #region--外设--

        PeripheralViewModel PeripheralViewModel();

        PowerSupplyViewModel PowerSupplyViewModel();

        //ResistiveViewModel ResistiveViewModel();

        //PressureViewModel PressureViewModel();

        LightViewModel LightViewModel();

       // ElectViewModel ElectViewModel();

        TempAndHumViewModel TempAndHumViewModel();

        CoolingWaterViewModel CoolingWaterViewModel();

        #endregion

        #region--监控--

        MonitorViewModel MonitorViewModel();

        IOMonViewModel IOMonViewModel();

        AxisMonViewModel AxisMonViewModel();

        PlcMonViewModel PlcMonViewModel();

        ReportViewModel ReportViewModel();

        #endregion

        #region--配方--

        RecipeViewModel RecipeViewModel();

        #endregion

        #region--参数--

        ParameBaseViewModel ParameBaseViewModel();

        LoadCalibrationViewModel LoadCalibrationViewModel();

        UnLoadCalibrationViewModel UnLoadCalibrationViewModel();

        AccuracyOffsetViewModel AccuracyOffsetViewModel();

        TeachingViewModel TeachingViewModel();

        #endregion

        #region--Error--
        _404ViewModel _404ViewModel();
        #endregion
    }
}
namespace IgniteAdmin.Managers.Main
{
    public class PlcManager
    {
        public static T GetPlcSignal<T>(int address)
        {
            return default(T);
        }


        public IPlc PLC { get; set; }

        public string Get()
        {
            return PLC.GetName();
        }
    }


    public interface IPlc
    {
        string GetName();
    }
}



namespace ConsoleLab.SmartTask
{
    public abstract class SmartDevice
    {
        public string Name { get; private set; }
        public bool IsOn { get; protected set; }
     protected SmartDevice(string name)
        {
            Name = name;
            IsOn = false;
        }
        public abstract void TurnOn();
        public abstract void TurnOff();
        public abstract void ShowStatus();
    }
}

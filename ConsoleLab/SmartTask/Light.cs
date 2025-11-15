
namespace ConsoleLab.SmartTask
{
    public class Light : SmartDevice
    {
        private int _brightness;
        public int Brightness
        {
            get => _brightness;
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.WriteLine($" Brightness o ile 100 arasinda olmalidi.");
                    return;
                }
                _brightness = value;
            }
        }
        public Light(string name, int brightness = 50) : base(name)
        {
            Brightness = brightness;
        }
        public override void TurnOn()
        {
            IsOn = true;
            Console.WriteLine($"{Name} yandi.(Brightness:{Brightness}%");
        }
        public override void TurnOff()
        {
            IsOn = false;
            Console.WriteLine($"{Name} sondu.");
        }
        public override void ShowStatus()
        {
            string onOffText = IsOn ? "Yandi" : "Sondu";
            Console.WriteLine($"[Light] {Name} hazirda {onOffText}, Brightness={Brightness}%");
        }
    }
}

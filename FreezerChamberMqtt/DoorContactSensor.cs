namespace FreezerChamberAutomation
{
    public class DoorContactSensor
    {
        public bool IsClosed { get; private set; } = true;

        public void SetClosed(bool closed)
        {
            IsClosed = closed;
        }
    }
}
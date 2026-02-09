using System;

namespace MiniSmartHomeLib
{
    public class PowerModule
    {
        public bool IsOnline { get; private set; }
        public bool IsPoweredOn { get; private set; }

        public void SetOnline(bool online)
        {
            IsOnline = online;

            // Optional (reasonable) behavior:
            // if it goes offline, power drops too.
            if (!IsOnline)
            {
                IsPoweredOn = false;
            }
        }

        public void TurnOn()
        {
            if (!IsOnline)
                throw new InvalidOperationException("Cannot turn on while offline.");

            IsPoweredOn = true;
        }

        public void TurnOff()
        {
            IsPoweredOn = false;
        }
    }
}

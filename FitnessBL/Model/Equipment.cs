using FitnessBL.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessBL.Model
{
    public class Equipment
    {
        private string _deviceType;

        public int EquipmentId { get;  set; }

        public string DeviceType
        {
            get => _deviceType;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DomeinException("Het type toestel mag niet leeg zijn.");
                _deviceType = value;
            }
        }

        public bool InMaintenance { get; private set; }

        public Equipment(int equipmentId, string deviceType, bool inMaintenance = false)
        {
            EquipmentId = equipmentId;
            DeviceType = deviceType;
            InMaintenance = inMaintenance;
        }

        public Equipment(string deviceType, bool inMaintenance = false)
        {
            if (string.IsNullOrWhiteSpace(deviceType))
                throw new DomeinException("Het type toestel mag niet leeg zijn.");

            DeviceType = deviceType;
            InMaintenance = inMaintenance;
        }

        public void SetInMaintenance(bool isInMaintenance)
        {
            InMaintenance = isInMaintenance;
        }

        public void UpdateDeviceType(string deviceType)
        {
            DeviceType = deviceType;
        }

    }
}

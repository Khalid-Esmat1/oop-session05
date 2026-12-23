using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{
    public abstract partial class Shipment
    {
        public enShipmentStatus Status { get; private set; } = enShipmentStatus.Ready;

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0) _deliveryFee = newFee;
            else Console.WriteLine("Delivery fee must be greater than 0");
        }
        public void UpdateWeight(double weight)
        {
            if (Weight < 0) return;

            double temp = Weight;
            Weight = weight;
            Console.WriteLine("");
        }
        public bool UpdateWeight(double weight, double packingWeight)
        {
            if (Weight < 0 || packingWeight < 0) return false;
            Weight = weight + packingWeight;
            return true;
        }


        public abstract void PrintShipment();
        public abstract Shipment CopyShipment();
        public abstract Shipment ShallowCopy();
        public abstract Shipment DeepCopy();


        public string GetTrackingStatus()
        {
            string status = "Unknown";
            switch (Status)
            {
                case enShipmentStatus.Ready:
                    status = "Ready";
                    break;
                case enShipmentStatus.OutForDelivery:
                    status = "Out For Delivery";
                    break;
                case enShipmentStatus.Deliverd:
                    status = "Deliverd";
                    break;
            }
            return status;
        }
        public void UpdateTrackingStatus(enShipmentStatus status)
        {
            this.Status = status;
            OnTrackingStatusChanged(status);
        }
        public partial void OnTrackingStatusChanged(enShipmentStatus newStatus)
        {
            Console.WriteLine($"{this.TrackingCode} || {newStatus}");
        }
    }
}

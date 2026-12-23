using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{
    public abstract partial class Shipment
    {
        private string _trackingCode = string.Empty;

        private string _description = string.Empty;
        private double _weight;
        private decimal _deliveryFee;


        public static int TotalShipmentCreated { get; private set; }
        public DeliveryAddress Destination { get; set; } = new DeliveryAddress();

        public abstract decimal EstimatedCost { get; }

        public string TrackingCode
        {
            get => _trackingCode;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }
        public string Description
        {
            get => _description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }
        public double Weight
        {
            get => _weight;
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get => _deliveryFee;
            private set
            {
                if (_deliveryFee > 0)
                    _deliveryFee = value;
            }
        }


        static Shipment()
        {
            TotalShipmentCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        public Shipment(string trackingCode, string description, double weight,
            decimal deliveryFee, DeliveryAddress destination)
        {
            _trackingCode = trackingCode;
            _description = description;
            _weight = weight;
            _deliveryFee = deliveryFee;
            if (destination != null) Destination = destination;
            else Destination = new DeliveryAddress();
            TotalShipmentCreated++;
        }
        public Shipment(string trackingCode)
                : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress())
        {
        }


        public static int GetTotalShipmentsCreated() => TotalShipmentCreated;

        public partial void OnTrackingStatusChanged(enShipmentStatus newStatus);
    }
}

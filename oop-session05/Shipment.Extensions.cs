using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this StandardShipment shipment)
        {
            return $"{shipment.TrackingCode}  || Standard " +
              $"|| {shipment.Weight} || {shipment.Status}";
        }
        public static string GetSummary(this ExpressShipment shipment)
        {
            return $"{shipment.TrackingCode}  || Express Shipment " +
               $"|| {shipment.Weight} || {shipment.Status}";
        }
        public static string GetSummary(this InternationalShipment shipment)
        {
            return $"{shipment.TrackingCode}  || International Shipment " +
               $"|| {shipment.Weight} || {shipment.Status}";
        }
        public static bool IsDeliverd(this Shipment shipment)
        {
            return shipment.Status == enShipmentStatus.Deliverd;
        }
    }
}

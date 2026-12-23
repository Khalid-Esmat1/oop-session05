using System;
using System.Runtime.CompilerServices;

namespace oop_session05;

   

public enum enShipmentStatus
    {
        Ready, OutForDelivery, Deliverd
    }


public class DeliveryAddress
{
    public string city { get; set; }
    public string street { get; set; }
    public int buildingNumber { get; set; }

    public DeliveryAddress()
    {
        city = "";
        street = "";
        buildingNumber = 0;
    }
    public DeliveryAddress(DeliveryAddress deliveryAddress)
    {
        this.city = deliveryAddress.city;
        this.street = deliveryAddress.street;
        buildingNumber = deliveryAddress.buildingNumber;
    }
    public string GetFullAddress()
    {
        return $"{city} , {street} , {buildingNumber}";
    }

}

public class DeliveryCenter
{
    private Shipment[] _shipments;
    public string CenterName { get; set; }
    public Driver Driver { get; set; }
    public DeliveryCenter()
    {
        _shipments = new Shipment[20];
    }
    public Shipment this[int position]
    {
        get
        {
            if (position < 10 || position > 0)
                return _shipments[position];
            else return null;
        }
        set
        {
            if (position < 10 || position > 0)
                _shipments[position] = value;
            else throw new Exception("Position is not valid.");
        }
    }
    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (Shipment sh in _shipments)
            {
                if (sh?.TrackingCode == trackingCode) return sh;
            }
            return null;
        }
        //private set
        //{
        //    for (int i = 0; i < 10; i++)
        //    {
        //        if (_shipments[i].TrackingCode == trackingCode) _shipments = value;
        //    }
        //}
    }



    public bool AddShipment(Shipment shipment)
    {
        for (int i = 1; i < 10; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }
    public bool RemoveShipment(string trackingCode)
    {
        if (trackingCode == null) return false;
        for (int i = 1; i < 10; i++)
        {
            if (_shipments[i]?.TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }
        return false;
    }
    public void Print(int index)
    {
        if (index > 0 && index < 10 && _shipments[index] != null)
        {
            Console.WriteLine($"\n=> Shipment with index {index} <=\n");
            //Console.WriteLine($"Tracking Code : {_shipments[index].TrackingCode}");
            //Console.WriteLine($"Description : {_shipments[index].Description}");
            //Console.WriteLine($"Delivery Fee : {_shipments[index].DeliveryFee}");
            //Console.WriteLine($"Destination : {_shipments[index].Destination.GetFullAddress()}\n");
            _shipments[index].PrintShipment();
        }
    }
    public void PrintAllShipments()
    {
        Console.WriteLine("\n Print all shipments.\n");
        Console.WriteLine($"Driver Name : {Driver?.FullName}\n");
        for (int i = 1; i < 10; i++)
        {
            if (_shipments[i] != null)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine("\n");
            }
        }
    }

    public void PrintTrackingStatuses()
    {
        Console.WriteLine("Print Tracking Statuses");
        ITrackable[] trackable = _shipments.Cast<ITrackable>().ToArray();
        for (int i = 0; i < 10; i++)
        {
            if (_shipments[i] == null) continue;
            Console.WriteLine($"Shipment {_shipments[i]?.TrackingCode} is {trackable[i]?.GetTrackingStatus()}");
        }
    }
    public void PrintInsurances()
    {
        Console.WriteLine("Print Insurances");
        IInsurable[] insurance = _shipments.Cast<IInsurable>().ToArray();
        for (int i = 0; i < 10; i++)
        {
            if (_shipments[i] == null) continue;
            Console.WriteLine($"Shipment {_shipments[i]?.TrackingCode} is {insurance[i]?.CalculateInsurance()}");
        }
    }
}
public static class DeliveryUtilities
{
    public static void PritnTitle()
    {
        Console.WriteLine("Delivery Center");
    }
    public static void PritnSeperator()
    {
        Console.WriteLine("==========================");
    }

}


public class StandardShipment : Shipment, ITrackable, IInsurable
    {
       
        public StandardShipment(string trackingCode, string description, double weight,
        decimal deliveryFee, DeliveryAddress destination) :
            base(trackingCode, description, weight, deliveryFee, destination)
        { }
        public StandardShipment(string trackingCode)
            : base(trackingCode, "Unknown", 1, 50, new DeliveryAddress())
        { }
        public StandardShipment(StandardShipment shipment) :
            base(shipment.TrackingCode, shipment.Description, shipment.Weight, shipment.DeliveryFee, shipment.Destination)
        { }

        public override void PrintShipment()
        {
            Console.WriteLine($"=> Standard Shipment <=\nTrackingCode : {TrackingCode}\n" +
                $"Description : {Description} \n Weight : {Weight} \n " +
                $"Delivery fee : {DeliveryFee} \n Estimated Cost : {EstimatedCost}\n");
        }

        public override decimal EstimatedCost
        {
            get => DeliveryFee + (decimal)(Weight * 5);
        }

       
        public decimal CalculateInsurance()
        {
            return (EstimatedCost * 5) / 100;
        }

        public override StandardShipment CopyShipment()
        {
            return new StandardShipment(this);
        }
        public override StandardShipment ShallowCopy()
        {
            return (StandardShipment)this.MemberwiseClone();
        }
        public override StandardShipment DeepCopy()
        {
            StandardShipment shipment = new StandardShipment(this);
            DeliveryAddress address = new DeliveryAddress(this.Destination);
            shipment.Destination = address;
            return shipment;
        }
    }
public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _ExtraFee = default;
        public decimal ExtraFee
        {
            get { return _ExtraFee; }
            set
            {
                if (value >= 0)
                {
                    _ExtraFee = value;
                }
            }
        }
        public ExpressShipment(string trackingCode, string description, double weight,
         decimal deliveryFee, DeliveryAddress destination, decimal extraFee) :
           base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        public ExpressShipment(string trackingCode)
           : base(trackingCode, "Unknown", 1, 50, new DeliveryAddress())
        {
        }
        public ExpressShipment(ExpressShipment shipment) :
           this(shipment.TrackingCode, shipment.Description, shipment.Weight, shipment.DeliveryFee, shipment.Destination, shipment.ExtraFee)
        { }
        public override decimal EstimatedCost
        {
            get => DeliveryFee + (decimal)(Weight * 5) + ExtraFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"=> Express Shipment <= \nTrackingCode : {TrackingCode}\n" +
                $"Description : {Description} \n Weight : {Weight} \n " +
                $"Delivery fee : {DeliveryFee} \n Estimated Cost : {EstimatedCost} \n" +
                $"Extra fee : {ExtraFee}\n");
        }
        
        public decimal CalculateInsurance()
        {
            return (EstimatedCost * 8) / 100;
        }

        public override ExpressShipment CopyShipment()
        {
            return new ExpressShipment(this);
        }
        public override ExpressShipment ShallowCopy()
        {
            return (ExpressShipment)this.MemberwiseClone();
        }
        public override ExpressShipment DeepCopy()
        {
            ExpressShipment shipment = new ExpressShipment(this);
            DeliveryAddress address = new DeliveryAddress(this.Destination);
            shipment.Destination = address;
            return shipment;
        }
    }
public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        
        private string _DestinationCountry = default;
        private decimal _CustomsFee = default;
        public string DesinationCountry
        {
            get { return _DestinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _DestinationCountry = value;
                }
            }
        }
        public decimal CustomsFee
        {
            get => _CustomsFee;
            set
            {
                if (value >= 0)
                {
                    _CustomsFee = value;
                }
            }
        }

        public InternationalShipment(string trackingCode, string description, double weight,
         decimal deliveryFee, DeliveryAddress destination, decimal customsFee, string destinationCountry) :
           base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomsFee = customsFee;
            DesinationCountry = destinationCountry;
        }

        public InternationalShipment(string trackingCode)
        : base(trackingCode, "Unknown", 1, 50, new DeliveryAddress())
        {

        }
        public InternationalShipment(InternationalShipment shipment) :
        this(shipment.TrackingCode, shipment.Description, shipment.Weight, shipment.DeliveryFee, shipment.Destination, shipment.CustomsFee, shipment.DesinationCountry)
        { }
        public override decimal EstimatedCost
        {
            get => DeliveryFee + (decimal)(Weight * 5) + _CustomsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"=> International Shipment <= \nTrackingCode : {TrackingCode}\n" +
                $"Description : {Description} \n Weight : {Weight} \n " +
                $"Delivery fee : {DeliveryFee} \n Estimated Cost : {EstimatedCost} \n" +
                $"Customs Fee : {CustomsFee} \n Destination Country : {DesinationCountry}\n");
        }

       
        public decimal CalculateInsurance()
        {
            return (EstimatedCost * 12) / 100;
        }

        public override InternationalShipment CopyShipment()
        {
            return new InternationalShipment(this);
        }
        public override InternationalShipment ShallowCopy()
        {
            return (InternationalShipment)this.MemberwiseClone();
        }
        public override InternationalShipment DeepCopy()
        {
            InternationalShipment shipment = new InternationalShipment(this);
            DeliveryAddress address = new DeliveryAddress(this.Destination);
            shipment.Destination = address;
            return shipment;
        }
    }


public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

    }



internal class Program
{

    public static void PrintShipment(ITrackable shipment)
    {
        if (shipment == null) return;
        Console.WriteLine($"Shipment is {shipment.GetTrackingStatus()}");
    }
    public static void PrintInsurance(IInsurable shipment)
    {

        if (shipment == null) return;
        Console.WriteLine($"Shipment Insurance is {shipment.CalculateInsurance()}");
    }
    static void Main(string[] args)
    {
        #region Q01
        // a) it copies the reference to the new object
        /* b) no , the location of the new object in the stack has the reference of 
         * the assigned object on the heap.
        */
        /* c)
         * coping its reference means that the two object have the same reference , any change
         * on one of them it will affect on another one.
         * coping the object means that each object has different reference.
         */
        #endregion

        #region Q02
        /* a) means that if we coping the object has value types & reference types,
         * compilier will create another location and coping the values to it.
         */
        // b) it creates a new object and create all nested objects to it.
        // c) the reference link will copy to it.
        // d) it will create a new nested objects with different reference.
        // e) for shallow if we copy an object then edit it , it will affect on the original one.
        #endregion

        #region Q03
        // a) static field is associated with class itself , Exist for lift time of applicaton.
        /* b) static method is also associated with class itself , cannot access 
         * non static fields.
         */
        /* c) it runs automatically when first object is created or before call any static member
        * , it runs one time through the program life.
         */
        // d) all its members is static , cannot create instance from it or inherit it.
        #endregion

        #region Q04
        // a) it is a syntax sugar by adding new feature to exist types without modifying it.
        // b) this.
        // c) in a static class.
        // d) it cannot access private members.
        #endregion

        #region Q05
        // a) it is a class that its defination is splited accross multible files.
        /* b) to enhance readability and maintance.
         *    allow team members to work on the same class in different files.
         *    organize large classes.
         */
        // c) method with only defination and its implementation in a different class.
        // d) the call is removed by compilier
        #endregion

        // Practical
        StandardShipment stShipment = new StandardShipment("305");
        StandardShipment stShipmentV2 = stShipment;
        #region Q01
        stShipment.UpdateDeliveryFee(900);

        // assigning object
        Console.WriteLine(stShipmentV2.DeliveryFee);

        stShipmentV2 = stShipment.CopyShipment();
        stShipment.UpdateDeliveryFee(1200);

        // coping object
        Console.WriteLine(stShipmentV2.DeliveryFee);
        #endregion

        #region Q02
        stShipmentV2 = stShipment.ShallowCopy();
        stShipment.Destination.buildingNumber = 100;

        Console.WriteLine(stShipmentV2.Destination.buildingNumber);

        #endregion

        #region Q03
        stShipmentV2 = stShipment.DeepCopy();
        stShipment.Destination.buildingNumber = 845;
        Console.WriteLine(stShipmentV2.Destination.buildingNumber);
        #endregion

        #region Q04
        Console.WriteLine(Shipment.TotalShipmentCreated);
        #endregion

        #region Q06
        Console.WriteLine($"Total objects was created is {Shipment.GetTotalShipmentsCreated()}");
        #endregion

        #region Q07
        DeliveryUtilities.PritnSeperator();
        DeliveryUtilities.PritnTitle();
        DeliveryUtilities.PritnSeperator();
        #endregion

        #region Q08
        Console.WriteLine(stShipment.GetSummary());
        Console.WriteLine(stShipment.IsDeliverd());
        #endregion

        #region Q10
        stShipment.UpdateTrackingStatus(enShipmentStatus.Deliverd);

        #endregion
    }
}









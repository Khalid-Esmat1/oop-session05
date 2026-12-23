using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{
    public interface ITrackable
    {
        public string GetTrackingStatus();
    }
    public interface IInsurable
    {
        public decimal CalculateInsurance();
    }
}

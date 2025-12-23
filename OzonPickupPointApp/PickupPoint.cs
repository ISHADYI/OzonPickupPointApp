using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OzonPickupPointApp
{
    public class PickupPoint
    {
        public string Address { get; set; }
        public List<Parcel> Parcels { get; set; }

        public PickupPoint(string address)
        {
            Address = address;
            Parcels = new List<Parcel>();
        }

        public void AddParcel(Parcel parcel)
        {
            Parcels.Add(parcel);
        }

        public int TotalItems()
        {
            return Parcels.Sum(p => p.ItemCount);
        }
    }
}

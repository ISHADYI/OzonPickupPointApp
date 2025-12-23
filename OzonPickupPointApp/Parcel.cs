using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OzonPickupPointApp
{
    public class Parcel
    {
        public string OrderNumber { get; set; }
        public double Weight { get; set; }
        public int ItemCount { get; set; }
        public ParcelCategory Category { get; set; }

        public Parcel(string orderNumber, double weight, int itemCount, ParcelCategory category)
        {
            OrderNumber = orderNumber;
            Weight = weight;
            ItemCount = itemCount;
            Category = category;
        }

        public void Upgrade(ParcelCategory newCategory)
        {
            Category = newCategory;
        }
    }
}

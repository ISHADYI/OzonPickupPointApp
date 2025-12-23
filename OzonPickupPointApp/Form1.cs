using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace OzonPickupPointApp
{
    public partial class MainForm : Form
    {
        List<PickupPoint> pickupPoints = new List<PickupPoint>();

        public MainForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            comboBoxCategory.DataSource = System.Enum.GetValues(typeof(ParcelCategory));
        }

        private void buttonAddParcel_Click(object sender, EventArgs e)
        {
            string address = textBoxAddress.Text;

            var point = pickupPoints.FirstOrDefault(p => p.Address == address);
            if (point == null)
            {
                point = new PickupPoint(address);
                pickupPoints.Add(point);
            }

            Parcel parcel = new Parcel(
                textBoxOrderNumber.Text,
                double.Parse(textBoxWeight.Text),
                int.Parse(textBoxItemCount.Text),
                (ParcelCategory)comboBoxCategory.SelectedItem
            );

            point.AddParcel(parcel);
            RefreshGrid();
        }
        private void RefreshGrid()
        {
            var data = pickupPoints
                .SelectMany(p => p.Parcels.Select(par => new
                {
                    p.Address,
                    par.OrderNumber,
                    par.Weight,
                    par.ItemCount,
                    Category = par.Category.ToString()
                }))
                .ToList();

            dataGridViewParcels.DataSource = data;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            List<string> lines = new List<string>();

            foreach (var point in pickupPoints)
            {
                foreach (var parcel in point.Parcels)
                {
                    string line = point.Address + ";" +
                                  parcel.OrderNumber + ";" +
                                  parcel.Weight + ";" +
                                  parcel.ItemCount + ";" +
                                  (int)parcel.Category;

                    lines.Add(line);
                }
            }

            File.WriteAllLines("data.txt", lines);
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            pickupPoints.Clear();

            if (!File.Exists("data.txt"))
                return;

            string[] lines = File.ReadAllLines("data.txt");

            foreach (string line in lines)
            {
                string[] parts = line.Split(';');

                string address = parts[0];
                string orderNumber = parts[1];
                double weight = double.Parse(parts[2]);
                int itemCount = int.Parse(parts[3]);
                ParcelCategory category = (ParcelCategory)int.Parse(parts[4]);

                PickupPoint point = pickupPoints
                    .FirstOrDefault(p => p.Address == address);

                if (point == null)
                {
                    point = new PickupPoint(address);
                    pickupPoints.Add(point);
                }

                Parcel parcel = new Parcel(orderNumber, weight, itemCount, category);
                point.AddParcel(parcel);
            }

            RefreshGrid();
        }

        private void buttonFindByWeight_Click(object sender, EventArgs e)
        {
            double weight = double.Parse(textBoxWeight.Text);

            var result = pickupPoints
                .SelectMany(p => p.Parcels)
                .Where(p => p.Weight == weight)
                .Select(p => new
                {
                    p.OrderNumber,
                    p.Weight,
                    p.ItemCount,
                    Category = p.Category.ToString()
                })
                .ToList();

            dataGridViewParcels.DataSource = result;
        }

        private void buttonSortPickupPoints_Click(object sender, EventArgs e)
        {
            var result = pickupPoints
        .OrderByDescending(p => p.TotalItems())
        .Select(p => new
        {
            p.Address,
            TotalItems = p.TotalItems()
        })
        .ToList();

            dataGridViewParcels.DataSource = result;
        }

        private void buttonGroupByCategory_Click(object sender, EventArgs e)
        {
            var result = pickupPoints
        .SelectMany(p => p.Parcels)
        .GroupBy(p => p.Category)
        .Select(g => new
        {
            Category = g.Key.ToString(),
            Count = g.Count()
        })
        .ToList();

            dataGridViewParcels.DataSource = result;
        }
    }
}

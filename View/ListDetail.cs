using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TSNN_LeLong.Controller;
using TSNN_LeLong.Model;

namespace TSNN_LeLong.View
{
    public partial class ListDetail : Form
    {
        MachineItemController machineItemController = new MachineItemController();
        MachineController machineController = new MachineController();
        public ListDetail()
        {
            InitializeComponent();

        }
        private void ListDetail_Load(object sender, EventArgs e)
        {
            LoadData();
            dataGridView1.Columns["NgayThayOngChi"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView1.Columns["NgayToiHan2"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView1.Columns["NgayThayCayChi"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView1.Columns["NgayToiHan"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void LoadData()
        {
            var lists = GetMachineMaintenance();

            dataGridView1.Rows.Clear();

            foreach (var row in lists)
            {
                int rowIndex = dataGridView1.Rows.Add();
                dataGridView1.Rows[rowIndex].Cells["colMachineID"].Value = row[0];
                dataGridView1.Rows[rowIndex].Cells["BoPhan"].Value = "Hóa Thành";
                dataGridView1.Rows[rowIndex].Cells["Xuong"].Value = machineController.GetMachineByID(row[0].ToString()).Loca;

                if (machineController.GetMachineByID(row[0].ToString()).Sta == 0)
                {
                    dataGridView1.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightGray;
                    continue;
                }

                dataGridView1.Rows[rowIndex].Cells["NgayThayOngChi"].Value = row[1];
                dataGridView1.Rows[rowIndex].Cells["NgayToiHan2"].Value = row[2];
                dataGridView1.Rows[rowIndex].Cells["NgayThayCayChi"].Value = row[3];
                dataGridView1.Rows[rowIndex].Cells["NgayToiHan"].Value = row[4];

                DateTime today = DateTime.Now;

                if (row[4] != null)
                {
                    DateTime nextDate = Convert.ToDateTime(row[4]);

                    if (nextDate < today)
                    {
                        dataGridView1.Rows[rowIndex].Cells["NgayToiHan"].Style.BackColor = Color.FromArgb(252, 127, 128);
                        dataGridView1.Rows[rowIndex].Cells["NgayThayCayChi"].Style.BackColor = Color.FromArgb(252, 127, 128);
                    }
                    else if ((nextDate - today).TotalDays <= 7)
                    {
                        dataGridView1.Rows[rowIndex].Cells["NgayToiHan"].Style.BackColor = Color.FromArgb(255, 255, 129);
                        dataGridView1.Rows[rowIndex].Cells["NgayThayCayChi"].Style.BackColor = Color.FromArgb(255, 255, 129);
                    }
                }

                if (row[2] != null)
                {
                    DateTime nextDate = Convert.ToDateTime(row[2]);

                    if (nextDate < today)
                    {
                        dataGridView1.Rows[rowIndex].Cells["NgayToiHan2"].Style.BackColor = Color.FromArgb(252, 127, 128);
                        dataGridView1.Rows[rowIndex].Cells["NgayThayOngChi"].Style.BackColor = Color.FromArgb(252, 127, 128);
                    }
                    else if ((nextDate - today).TotalDays <= 7)
                    {
                        dataGridView1.Rows[rowIndex].Cells["NgayToiHan2"].Style.BackColor = Color.FromArgb(255, 255, 129);
                        dataGridView1.Rows[rowIndex].Cells["NgayThayOngChi"].Style.BackColor = Color.FromArgb(255, 255, 129);
                    }
                }


            }
        }

        public List<object[]> GetMachineMaintenance()
        {
            List<MachineItem> machineItems = machineItemController.GetAllMachineItems();

            var result = machineItems
                .GroupBy(x => x.MachineID)
                .Select(g => new object[]
                {
                    g.Key,

                    g.FirstOrDefault(x => x.ItemName == "Ống chì")
                        ?.LastMaintenanceDate,

                    g.FirstOrDefault(x => x.ItemName == "Ống chì")
                        ?.NextMaintenanceDate,

                    g.FirstOrDefault(x => x.ItemName == "Cây chì")
                        ?.LastMaintenanceDate,

                    g.FirstOrDefault(x => x.ItemName == "Cây chì")
                        ?.NextMaintenanceDate
                 })
                .ToList();

            return result;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

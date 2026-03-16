using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TSNN_LeLong.Controller;
using TSNN_LeLong.Model;

namespace TSNN_LeLong.View
{
    public partial class UpdateChagerInfo : Form
    {
        MachineItemController machineItemController = new MachineItemController();
        UsersController userController = new UsersController();
        MachineController machineController = new MachineController();

        private string machineID;

        DateTime originalNgayThayOngChi;
        DateTime originalNgayThayCayChi;

        private bool isFormLoaded = false;

        // Event để báo HomePage refresh
        public event Action DataUpdated;

        public UpdateChagerInfo(string machineID)
        {
            InitializeComponent();

            this.machineID = machineID;

            dtpThayOngChi.Format = DateTimePickerFormat.Custom;
            dtpThayOngChi.CustomFormat = "dd/MM/yyyy";

            tdpThayCayChi.Format = DateTimePickerFormat.Custom;
            tdpThayCayChi.CustomFormat = "dd/MM/yyyy";

            lblNameTW.Text = machineID + " 充電機項目資訊更新";
            lblNameVN.Text = "CẬP NHẬT THÔNG TIN HẠNG MỤC MÁY SẠC " + machineID;

            txtMachineID.Text = machineID;

            Machine machine = machineController.GetMachineByID(machineID);
            txtFac.Text = machine.Loca;

            LoadMachineItems();

            isFormLoaded = true;
        }

        private void LoadMachineItems()
        {
            List<MachineItem> items = machineItemController.GetItemsByMachine(machineID);

            foreach (MachineItem item in items)
            {
                if (item.ItemName == "Ống chì")
                {
                    dtpThayOngChi.Value = item.LastMaintenanceDate;
                    txtToiHanOngChi.Text = item.NextMaintenanceDate.ToString("dd/MM/yyyy");

                    originalNgayThayOngChi = item.LastMaintenanceDate;
                }
                else if (item.ItemName == "Cây chì")
                {
                    tdpThayCayChi.Value = item.LastMaintenanceDate;
                    txttToiHanCayChi.Text = item.NextMaintenanceDate.ToString("dd/MM/yyyy");

                    originalNgayThayCayChi = item.LastMaintenanceDate;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            List<MachineItem> itemsToUpdate = new List<MachineItem>();

            DateTime ngayThayOngChi = dtpThayOngChi.Value;
            DateTime ngayThayCayChi = tdpThayCayChi.Value;

            if (ngayThayOngChi != originalNgayThayOngChi)
            {
                itemsToUpdate.Add(new MachineItem
                {
                    MachineID = machineID,
                    ItemName = "Ống chì",
                    LastMaintenanceDate = ngayThayOngChi,
                    NextMaintenanceDate = ngayThayOngChi.AddDays(180)
                });

                originalNgayThayOngChi = ngayThayOngChi;
            }

            if (ngayThayCayChi != originalNgayThayCayChi)
            {
                itemsToUpdate.Add(new MachineItem
                {
                    MachineID = machineID,
                    ItemName = "Cây chì",
                    LastMaintenanceDate = ngayThayCayChi,
                    NextMaintenanceDate = ngayThayCayChi.AddDays(90)
                });

                originalNgayThayCayChi = ngayThayCayChi;
            }

            if (itemsToUpdate.Count > 0)
            {
                machineItemController.UpdateMachineItems(itemsToUpdate);

                MessageBox.Show("Cập nhật thành công");

                // Báo HomePage refresh
                DataUpdated?.Invoke();
            }
            else
            {
                MessageBox.Show("Không có dữ liệu thay đổi");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtUserID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string userID = txtUserID.Text.Trim();

                Users user = userController.GetUserById(userID);

                if (user != null)
                    txtFullName.Text = user.FullName;
                else
                    MessageBox.Show("Không tìm thấy nhân viên");
            }
        }

        private void dtpThayOngChi_ValueChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;

            DateTime nextDate = dtpThayOngChi.Value.AddDays(180);
            txtToiHanOngChi.Text = nextDate.ToString("dd/MM/yyyy");
        }

        private void tdpThayCayChi_ValueChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;

            DateTime nextDate = tdpThayCayChi.Value.AddDays(90);
            txttToiHanCayChi.Text = nextDate.ToString("dd/MM/yyyy");
        }
    }
}
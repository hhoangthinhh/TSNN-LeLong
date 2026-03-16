namespace TSNN_LeLong.View
{
    partial class MachineCard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMachineID = new Label();
            lblLoca = new Label();
            lblSta = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblMachineID
            // 
            lblMachineID.AutoSize = true;
            lblMachineID.Location = new Point(122, 11);
            lblMachineID.Name = "lblMachineID";
            lblMachineID.Size = new Size(42, 27);
            lblMachineID.TabIndex = 0;
            lblMachineID.Text = "H1";
            // 
            // lblLoca
            // 
            lblLoca.AutoSize = true;
            lblLoca.Font = new Font("Arial", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblLoca.Location = new Point(3, 11);
            lblLoca.Name = "lblLoca";
            lblLoca.Size = new Size(110, 26);
            lblLoca.TabIndex = 1;
            lblLoca.Text = "Xưởng: H";
            // 
            // lblSta
            // 
            lblSta.AutoSize = true;
            lblSta.Font = new Font("Arial", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblSta.Location = new Point(3, 48);
            lblSta.Name = "lblSta";
            lblSta.Size = new Size(222, 26);
            lblSta.TabIndex = 2;
            lblSta.Text = "Trạng thái: Cảnh báo";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLightLight;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(lblSta);
            panel1.Controls.Add(lblLoca);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(5, 51);
            panel1.Name = "panel1";
            panel1.Size = new Size(276, 101);
            panel1.TabIndex = 3;
            // 
            // MachineCard
            // 
            AutoScaleDimensions = new SizeF(13F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(lblMachineID);
            Controls.Add(panel1);
            Font = new Font("Arial", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 163);
            Margin = new Padding(5);
            Name = "MachineCard";
            Padding = new Padding(5, 0, 5, 5);
            Size = new Size(286, 157);
            DoubleClick += MachineCard_DoubleClick;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMachineID;
        private Label lblLoca;
        private Label lblSta;
        private Panel panel1;
    }
}

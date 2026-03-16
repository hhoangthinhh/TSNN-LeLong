namespace TSNN_LeLong.View
{
    partial class Filter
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            panel2 = new Panel();
            checkedListBox1 = new CheckedListBox();
            btnFilter = new Button();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.Location = new Point(152, 14);
            label1.Name = "label1";
            label1.Size = new Size(127, 38);
            label1.TabIndex = 1;
            label1.Text = "篩選 Lọc";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlLightLight;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(checkedListBox1);
            panel2.Location = new Point(34, 66);
            panel2.Name = "panel2";
            panel2.Size = new Size(384, 143);
            panel2.TabIndex = 3;
            // 
            // checkedListBox1
            // 
            checkedListBox1.CheckOnClick = true;
            checkedListBox1.Dock = DockStyle.Fill;
            checkedListBox1.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 163);
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.ImeMode = ImeMode.Off;
            checkedListBox1.Items.AddRange(new object[] { "Vượt cảnh báo", "Cảnh báo", "Đang sửa chữa", "Đang hoạt động" });
            checkedListBox1.Location = new Point(0, 0);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(380, 139);
            checkedListBox1.TabIndex = 0;
            checkedListBox1.ItemCheck += checkedListBox1_ItemCheck;
            checkedListBox1.SelectedIndexChanged += checkedListBox1_SelectedIndexChanged;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = SystemColors.Control;
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.FlatStyle = FlatStyle.Popup;
            btnFilter.Font = new Font("Arial", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnFilter.Location = new Point(305, 217);
            btnFilter.Margin = new Padding(5);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(111, 40);
            btnFilter.TabIndex = 4;
            btnFilter.Text = "Đồng ý";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // Filter
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 276);
            Controls.Add(btnFilter);
            Controls.Add(panel2);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Filter";
            Text = "Filter";
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel2;
        private CheckedListBox checkedListBox1;
        private Button btnFilter;
    }
}
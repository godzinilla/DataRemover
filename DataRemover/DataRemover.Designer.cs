namespace DataRemover
{
    partial class DataRemover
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DataRemover));
            this.cbAll = new System.Windows.Forms.CheckBox();
            this.cbAppData = new System.Windows.Forms.CheckBox();
            this.cbTemporary = new System.Windows.Forms.CheckBox();
            this.cbS4N = new System.Windows.Forms.CheckBox();
            this.cbUIA = new System.Windows.Forms.CheckBox();
            this.cbTIP = new System.Windows.Forms.CheckBox();
            this.btnClearChecked = new System.Windows.Forms.Button();
            this.info_1 = new System.Windows.Forms.Label();
            this.info_2 = new System.Windows.Forms.Label();
            this.ttAppData = new System.Windows.Forms.ToolTip(this.components);
            this.ttTemporary = new System.Windows.Forms.ToolTip(this.components);
            this.ttS4N = new System.Windows.Forms.ToolTip(this.components);
            this.ttUIA = new System.Windows.Forms.ToolTip(this.components);
            this.ttTIP = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // cbAll
            // 
            this.cbAll.AutoSize = true;
            this.cbAll.Checked = true;
            this.cbAll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbAll.Location = new System.Drawing.Point(15, 51);
            this.cbAll.Name = "cbAll";
            this.cbAll.Size = new System.Drawing.Size(122, 17);
            this.cbAll.TabIndex = 8;
            this.cbAll.Text = "select / deselect all";
            this.cbAll.UseVisualStyleBackColor = true;
            this.cbAll.CheckedChanged += new System.EventHandler(this.cbAll_CheckedChanged);
            // 
            // cbAppData
            // 
            this.cbAppData.AutoSize = true;
            this.cbAppData.Checked = true;
            this.cbAppData.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbAppData.Location = new System.Drawing.Point(15, 74);
            this.cbAppData.Name = "cbAppData";
            this.cbAppData.Size = new System.Drawing.Size(108, 17);
            this.cbAppData.TabIndex = 0;
            this.cbAppData.Text = "%appdata% Silk";
            this.cbAppData.UseVisualStyleBackColor = true;
            this.cbAppData.CheckedChanged += new System.EventHandler(this.cbAppData_CheckedChanged);
            // 
            // cbTemporary
            // 
            this.cbTemporary.AutoSize = true;
            this.cbTemporary.Checked = true;
            this.cbTemporary.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbTemporary.Location = new System.Drawing.Point(15, 97);
            this.cbTemporary.Name = "cbTemporary";
            this.cbTemporary.Size = new System.Drawing.Size(70, 17);
            this.cbTemporary.TabIndex = 1;
            this.cbTemporary.Text = "%temp%";
            this.cbTemporary.UseVisualStyleBackColor = true;
            this.cbTemporary.CheckedChanged += new System.EventHandler(this.cbTemporary_CheckedChanged);
            // 
            // cbS4N
            // 
            this.cbS4N.AutoSize = true;
            this.cbS4N.Checked = true;
            this.cbS4N.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbS4N.Location = new System.Drawing.Point(15, 120);
            this.cbS4N.Name = "cbS4N";
            this.cbS4N.Size = new System.Drawing.Size(126, 17);
            this.cbS4N.TabIndex = 3;
            this.cbS4N.Text = "S4N: TestResults dir";
            this.cbS4N.UseVisualStyleBackColor = true;
            this.cbS4N.CheckedChanged += new System.EventHandler(this.cbS4N_CheckedChanged);
            // 
            // cbUIA
            // 
            this.cbUIA.AutoSize = true;
            this.cbUIA.Checked = true;
            this.cbUIA.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbUIA.Location = new System.Drawing.Point(15, 143);
            this.cbUIA.Name = "cbUIA";
            this.cbUIA.Size = new System.Drawing.Size(124, 17);
            this.cbUIA.TabIndex = 4;
            this.cbUIA.Text = "UIA: TestResults dir";
            this.cbUIA.UseVisualStyleBackColor = true;
            this.cbUIA.CheckedChanged += new System.EventHandler(this.cbUIA_CheckedChanged);
            // 
            // cbTIP
            // 
            this.cbTIP.AutoSize = true;
            this.cbTIP.Checked = true;
            this.cbTIP.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbTIP.Location = new System.Drawing.Point(15, 164);
            this.cbTIP.Name = "cbTIP";
            this.cbTIP.Size = new System.Drawing.Size(104, 17);
            this.cbTIP.TabIndex = 5;
            this.cbTIP.Text = "TIP: TestResults";
            this.cbTIP.UseVisualStyleBackColor = true;
            this.cbTIP.CheckedChanged += new System.EventHandler(this.cbTIP_CheckedChanged);
            // 
            // btnClearChecked
            // 
            this.btnClearChecked.Location = new System.Drawing.Point(30, 189);
            this.btnClearChecked.Name = "btnClearChecked";
            this.btnClearChecked.Size = new System.Drawing.Size(140, 25);
            this.btnClearChecked.TabIndex = 6;
            this.btnClearChecked.Text = "Clear Checked";
            this.btnClearChecked.UseVisualStyleBackColor = true;
            this.btnClearChecked.Click += new System.EventHandler(this.btnClearChecked_Click);
            // 
            // info_1
            // 
            this.info_1.AutoSize = true;
            this.info_1.Location = new System.Drawing.Point(15, 16);
            this.info_1.Name = "info_1";
            this.info_1.Size = new System.Drawing.Size(168, 13);
            this.info_1.TabIndex = 7;
            this.info_1.Text = "Select folders you want to clear";
            // 
            // info_2
            // 
            this.info_2.AutoSize = true;
            this.info_2.Location = new System.Drawing.Point(25, 29);
            this.info_2.Name = "info_2";
            this.info_2.Size = new System.Drawing.Size(151, 13);
            this.info_2.TabIndex = 9;
            this.info_2.Text = "(folder directory in tooltips):";
            // 
            // ttAppData
            // 
            this.ttAppData.UseAnimation = false;
            this.ttAppData.UseFading = false;
            this.ttAppData.Popup += new System.Windows.Forms.PopupEventHandler(this.ttAppData_Popup);
            // 
            // ttTemporary
            // 
            this.ttTemporary.UseAnimation = false;
            this.ttTemporary.UseFading = false;
            this.ttTemporary.Popup += new System.Windows.Forms.PopupEventHandler(this.ttTemporary_Popup);
            // 
            // ttS4N
            // 
            this.ttS4N.UseAnimation = false;
            this.ttS4N.UseFading = false;
            this.ttS4N.Popup += new System.Windows.Forms.PopupEventHandler(this.ttS4N_Popup);
            // 
            // ttUIA
            // 
            this.ttUIA.UseAnimation = false;
            this.ttUIA.UseFading = false;
            this.ttUIA.Popup += new System.Windows.Forms.PopupEventHandler(this.ttUIA_Popup);
            // 
            // ttTIP
            // 
            this.ttTIP.UseAnimation = false;
            this.ttTIP.UseFading = false;
            this.ttTIP.Popup += new System.Windows.Forms.PopupEventHandler(this.ttTIP_Popup);
            // 
            // DataRemover
            // 
            this.AcceptButton = this.btnClearChecked;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(194, 226);
            this.Controls.Add(this.cbAll);
            this.Controls.Add(this.cbAppData);
            this.Controls.Add(this.cbTemporary);
            this.Controls.Add(this.cbS4N);
            this.Controls.Add(this.cbUIA);
            this.Controls.Add(this.cbTIP);
            this.Controls.Add(this.btnClearChecked);
            this.Controls.Add(this.info_1);
            this.Controls.Add(this.info_2);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DataRemover";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Text = "Data Remover";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.DataRemover_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox cbAll;
        private System.Windows.Forms.CheckBox cbAppData;
        private System.Windows.Forms.CheckBox cbTemporary;
        private System.Windows.Forms.CheckBox cbS4N;
        private System.Windows.Forms.CheckBox cbUIA;
        private System.Windows.Forms.CheckBox cbTIP;
        //private System.Windows.Forms.CheckBox cbS4N_4110X;
        //private System.Windows.Forms.CheckBox cbS4N_4111X;
        //private System.Windows.Forms.CheckBox cbS4N_4112X;
        private System.Windows.Forms.Button btnClearChecked;
        private System.Windows.Forms.Label info_1;
        private System.Windows.Forms.Label info_2;
        private System.Windows.Forms.ToolTip ttAppData;
        private System.Windows.Forms.ToolTip ttTemporary;
        private System.Windows.Forms.ToolTip ttS4N;
        private System.Windows.Forms.ToolTip ttUIA;
        private System.Windows.Forms.ToolTip ttTIP;
        //private System.Windows.Forms.ToolTip ttS4N_4110X;
        //private System.Windows.Forms.ToolTip ttS4N_4111X;
        //private System.Windows.Forms.ToolTip ttS4N_4112X;
    }
}


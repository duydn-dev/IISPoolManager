namespace IISPoolManager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblLastCheck;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Button btnCheckNow;
        private System.Windows.Forms.Button btnStartMonitoring;
        private System.Windows.Forms.Button btnStopMonitoring;
        private System.Windows.Forms.Label lblServiceStatus;
        private System.Windows.Forms.Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblLastCheck = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.btnCheckNow = new System.Windows.Forms.Button();
            this.btnStartMonitoring = new System.Windows.Forms.Button();
            this.btnStopMonitoring = new System.Windows.Forms.Button();
            this.lblServiceStatus = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblLastCheck
            this.lblLastCheck.AutoSize = true;
            this.lblLastCheck.Location = new System.Drawing.Point(12, 40);
            this.lblLastCheck.Name = "lblLastCheck";
            this.lblLastCheck.Size = new System.Drawing.Size(116, 13);
            this.lblLastCheck.TabIndex = 0;
            this.lblLastCheck.Text = "Lần kiểm tra cuối: N/A";

            // lblServiceStatus
            this.lblServiceStatus.AutoSize = true;
            this.lblServiceStatus.Location = new System.Drawing.Point(12, 65);
            this.lblServiceStatus.Name = "lblServiceStatus";
            this.lblServiceStatus.Size = new System.Drawing.Size(91, 13);
            this.lblServiceStatus.TabIndex = 1;
            this.lblServiceStatus.Text = "Trạng thái IIS: N/A";

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Giám sát IIS Application Pools";

            // txtLog
            this.txtLog.Location = new System.Drawing.Point(15, 90);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(570, 300);
            this.txtLog.TabIndex = 3;

            // btnCheckNow
            this.btnCheckNow.Location = new System.Drawing.Point(15, 400);
            this.btnCheckNow.Name = "btnCheckNow";
            this.btnCheckNow.Size = new System.Drawing.Size(120, 30);
            this.btnCheckNow.TabIndex = 4;
            this.btnCheckNow.Text = "Kiểm tra ngay";
            this.btnCheckNow.UseVisualStyleBackColor = true;
            this.btnCheckNow.Click += new System.EventHandler(this.btnCheckNow_Click);

            // btnStartMonitoring
            this.btnStartMonitoring.Location = new System.Drawing.Point(150, 400);
            this.btnStartMonitoring.Name = "btnStartMonitoring";
            this.btnStartMonitoring.Size = new System.Drawing.Size(120, 30);
            this.btnStartMonitoring.TabIndex = 5;
            this.btnStartMonitoring.Text = "Bắt đầu giám sát";
            this.btnStartMonitoring.UseVisualStyleBackColor = true;
            this.btnStartMonitoring.Click += new System.EventHandler(this.btnStartMonitoring_Click);

            // btnStopMonitoring
            this.btnStopMonitoring.Location = new System.Drawing.Point(285, 400);
            this.btnStopMonitoring.Name = "btnStopMonitoring";
            this.btnStopMonitoring.Size = new System.Drawing.Size(120, 30);
            this.btnStopMonitoring.TabIndex = 6;
            this.btnStopMonitoring.Text = "Dừng giám sát";
            this.btnStopMonitoring.UseVisualStyleBackColor = true;
            this.btnStopMonitoring.Click += new System.EventHandler(this.btnStopMonitoring_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 450);
            this.Controls.Add(this.btnStopMonitoring);
            this.Controls.Add(this.btnStartMonitoring);
            this.Controls.Add(this.btnCheckNow);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblServiceStatus);
            this.Controls.Add(this.lblLastCheck);
            this.Name = "Form1";
            this.Text = "IIS Pool Monitor";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
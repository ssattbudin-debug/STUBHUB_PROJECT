namespace STUBHUB_PROJECT
{
    partial class AdminTransactionsForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnSeatingPricing = new System.Windows.Forms.Button();
            this.btnManageEvents = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvTransactions = new System.Windows.Forms.DataGridView();
            this.btnRefundBooking = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtSearchCustomer = new System.Windows.Forms.TextBox();
            this.pnlStatsSummary = new System.Windows.Forms.Panel();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblTotalBookings = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.pnlStatsSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MidnightBlue;
            this.panel1.Controls.Add(this.button5);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.btnSeatingPricing);
            this.panel1.Controls.Add(this.btnManageEvents);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(326, 683);
            this.panel1.TabIndex = 2;
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.Navy;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.ForeColor = System.Drawing.Color.AliceBlue;
            this.button5.Location = new System.Drawing.Point(60, 572);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(208, 49);
            this.button5.TabIndex = 2;
            this.button5.Text = "Admin Profile";
            this.button5.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Navy;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.AliceBlue;
            this.button4.Location = new System.Drawing.Point(34, 363);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(273, 59);
            this.button4.TabIndex = 4;
            this.button4.Text = "User Accounts";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Navy;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.AliceBlue;
            this.button3.Location = new System.Drawing.Point(34, 279);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(273, 68);
            this.button3.TabIndex = 3;
            this.button3.Text = "Transactions and Bookings";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // btnSeatingPricing
            // 
            this.btnSeatingPricing.BackColor = System.Drawing.Color.Navy;
            this.btnSeatingPricing.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSeatingPricing.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSeatingPricing.ForeColor = System.Drawing.Color.AliceBlue;
            this.btnSeatingPricing.Location = new System.Drawing.Point(34, 201);
            this.btnSeatingPricing.Name = "btnSeatingPricing";
            this.btnSeatingPricing.Size = new System.Drawing.Size(273, 59);
            this.btnSeatingPricing.TabIndex = 2;
            this.btnSeatingPricing.Text = "Seating and  Pricing";
            this.btnSeatingPricing.UseVisualStyleBackColor = false;
            this.btnSeatingPricing.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnManageEvents
            // 
            this.btnManageEvents.BackColor = System.Drawing.Color.Navy;
            this.btnManageEvents.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnManageEvents.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageEvents.ForeColor = System.Drawing.Color.AliceBlue;
            this.btnManageEvents.Location = new System.Drawing.Point(34, 121);
            this.btnManageEvents.Name = "btnManageEvents";
            this.btnManageEvents.Size = new System.Drawing.Size(273, 59);
            this.btnManageEvents.TabIndex = 1;
            this.btnManageEvents.Text = "Manage Events";
            this.btnManageEvents.UseVisualStyleBackColor = false;
            this.btnManageEvents.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Transparent;
            this.label1.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label1.Location = new System.Drawing.Point(412, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(492, 27);
            this.label1.TabIndex = 4;
            this.label1.Text = "Customer Booking and Transaction History";
            // 
            // dgvTransactions
            // 
            this.dgvTransactions.BackgroundColor = System.Drawing.Color.MidnightBlue;
            this.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransactions.GridColor = System.Drawing.SystemColors.ButtonShadow;
            this.dgvTransactions.Location = new System.Drawing.Point(356, 159);
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.RowHeadersWidth = 51;
            this.dgvTransactions.RowTemplate.Height = 24;
            this.dgvTransactions.Size = new System.Drawing.Size(770, 150);
            this.dgvTransactions.TabIndex = 5;
            // 
            // btnRefundBooking
            // 
            this.btnRefundBooking.BackColor = System.Drawing.Color.Navy;
            this.btnRefundBooking.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRefundBooking.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefundBooking.ForeColor = System.Drawing.Color.AliceBlue;
            this.btnRefundBooking.Location = new System.Drawing.Point(541, 470);
            this.btnRefundBooking.Name = "btnRefundBooking";
            this.btnRefundBooking.Size = new System.Drawing.Size(227, 44);
            this.btnRefundBooking.TabIndex = 6;
            this.btnRefundBooking.Text = "Refund / Cancel Order";
            this.btnRefundBooking.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnRefundBooking.UseVisualStyleBackColor = false;
            this.btnRefundBooking.Click += new System.EventHandler(this.btnRefundBooking_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.Navy;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExport.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.Color.AliceBlue;
            this.btnExport.Location = new System.Drawing.Point(831, 470);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(148, 44);
            this.btnExport.TabIndex = 7;
            this.btnExport.Text = "Print Report";
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Transparent;
            this.label2.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label2.Location = new System.Drawing.Point(413, 117);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "Search Customer:";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtSearchCustomer
            // 
            this.txtSearchCustomer.Location = new System.Drawing.Point(575, 117);
            this.txtSearchCustomer.Name = "txtSearchCustomer";
            this.txtSearchCustomer.Size = new System.Drawing.Size(185, 22);
            this.txtSearchCustomer.TabIndex = 10;
            this.txtSearchCustomer.TextChanged += new System.EventHandler(this.txtSearchCustomer_TextChanged);
            // 
            // pnlStatsSummary
            // 
            this.pnlStatsSummary.BackColor = System.Drawing.Color.Transparent;
            this.pnlStatsSummary.Controls.Add(this.lblTotalRevenue);
            this.pnlStatsSummary.Controls.Add(this.lblTotalBookings);
            this.pnlStatsSummary.Location = new System.Drawing.Point(356, 339);
            this.pnlStatsSummary.Name = "pnlStatsSummary";
            this.pnlStatsSummary.Size = new System.Drawing.Size(770, 100);
            this.pnlStatsSummary.TabIndex = 13;
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.Transparent;
            this.lblTotalRevenue.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.lblTotalRevenue.Location = new System.Drawing.Point(14, 59);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(200, 20);
            this.lblTotalRevenue.TabIndex = 16;
            this.lblTotalRevenue.Text = "Total Revenue: RM 0.00";
            this.lblTotalRevenue.Click += new System.EventHandler(this.lblTotalRevenue_Click);
            // 
            // lblTotalBookings
            // 
            this.lblTotalBookings.AutoSize = true;
            this.lblTotalBookings.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalBookings.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBookings.ForeColor = System.Drawing.Color.Transparent;
            this.lblTotalBookings.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.lblTotalBookings.Location = new System.Drawing.Point(13, 31);
            this.lblTotalBookings.Name = "lblTotalBookings";
            this.lblTotalBookings.Size = new System.Drawing.Size(233, 20);
            this.lblTotalBookings.TabIndex = 15;
            this.lblTotalBookings.Text = "Settled Bookings: 0 Tickets";
            this.lblTotalBookings.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Transparent;
            this.label3.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label3.Location = new System.Drawing.Point(369, 339);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(173, 20);
            this.label3.TabIndex = 14;
            this.label3.Text = "Live Sales Summary";
            // 
            // AdminTransactionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CadetBlue;
            this.BackgroundImage = global::STUBHUB_PROJECT.Properties.Resources.Admin_Dashboard__2_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1175, 683);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pnlStatsSummary);
            this.Controls.Add(this.txtSearchCustomer);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnRefundBooking);
            this.Controls.Add(this.dgvTransactions);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "AdminTransactionsForm";
            this.Text = "AdmiTransactionsForm";
            this.Load += new System.EventHandler(this.AdminTransactionsForm_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.pnlStatsSummary.ResumeLayout(false);
            this.pnlStatsSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnSeatingPricing;
        private System.Windows.Forms.Button btnManageEvents;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvTransactions;
        private System.Windows.Forms.Button btnRefundBooking;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txtSearchCustomer;
        private System.Windows.Forms.Panel pnlStatsSummary;
        private System.Windows.Forms.Label lblTotalBookings;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTotalRevenue;
    }
}
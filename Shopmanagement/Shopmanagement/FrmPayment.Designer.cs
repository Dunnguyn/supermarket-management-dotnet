namespace Shopmanagement
{
    partial class FrmPayment
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.pnlMethods = new System.Windows.Forms.Panel();
            this.btnBankQR = new System.Windows.Forms.Button();
            this.btnCard = new System.Windows.Forms.Button();
            this.btnCash = new System.Windows.Forms.Button();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.pnlCustomer = new System.Windows.Forms.Panel();
            this.lblCustomerPays = new System.Windows.Forms.Label();
            this.txtCustomerPays = new System.Windows.Forms.TextBox();
            this.btn1000k = new System.Windows.Forms.Button();
            this.btn500k = new System.Windows.Forms.Button();
            this.btn200k = new System.Windows.Forms.Button();
            this.btn100k = new System.Windows.Forms.Button();
            this.pnlChange = new System.Windows.Forms.Panel();
            this.lblChangeDue = new System.Windows.Forms.Label();
            this.lblChangeCaption = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnCompletePayment = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            this.pnlMethods.SuspendLayout();
            this.pnlCustomer.SuspendLayout();
            this.pnlChange.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(483, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(9, 7);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(99, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Payment";
            // 
            // pnlTotal
            // 
            this.pnlTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.pnlTotal.Controls.Add(this.lblTotalAmount);
            this.pnlTotal.Controls.Add(this.lblTotalCaption);
            this.pnlTotal.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTotal.Location = new System.Drawing.Point(0, 60);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(483, 59);
            this.pnlTotal.TabIndex = 1;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI Semibold", 19F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(63)))));
            this.lblTotalAmount.Location = new System.Drawing.Point(257, 3);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(216, 43);
            this.lblTotalAmount.TabIndex = 1;
            this.lblTotalAmount.Text = "₫0";
            this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(116)))), ((int)(((byte)(107)))));
            this.lblTotalCaption.Location = new System.Drawing.Point(10, 23);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(97, 20);
            this.lblTotalCaption.TabIndex = 0;
            this.lblTotalCaption.Text = "Total amount";
            // 
            // pnlMethods
            // 
            this.pnlMethods.BackColor = System.Drawing.Color.White;
            this.pnlMethods.Controls.Add(this.btnBankQR);
            this.pnlMethods.Controls.Add(this.btnCard);
            this.pnlMethods.Controls.Add(this.btnCash);
            this.pnlMethods.Controls.Add(this.lblPaymentMethod);
            this.pnlMethods.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMethods.Location = new System.Drawing.Point(0, 119);
            this.pnlMethods.Name = "pnlMethods";
            this.pnlMethods.Size = new System.Drawing.Size(483, 91);
            this.pnlMethods.TabIndex = 2;
            // 
            // btnBankQR
            // 
            this.btnBankQR.BackColor = System.Drawing.Color.White;
            this.btnBankQR.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(225)))), ((int)(((byte)(220)))));
            this.btnBankQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBankQR.Location = new System.Drawing.Point(248, 31);
            this.btnBankQR.Name = "btnBankQR";
            this.btnBankQR.Size = new System.Drawing.Size(112, 58);
            this.btnBankQR.TabIndex = 3;
            this.btnBankQR.Text = "Bank / QR";
            this.btnBankQR.UseVisualStyleBackColor = false;
            // 
            // btnCard
            // 
            this.btnCard.BackColor = System.Drawing.Color.White;
            this.btnCard.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(225)))), ((int)(((byte)(220)))));
            this.btnCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCard.Location = new System.Drawing.Point(129, 31);
            this.btnCard.Name = "btnCard";
            this.btnCard.Size = new System.Drawing.Size(112, 58);
            this.btnCard.TabIndex = 2;
            this.btnCard.Text = "Card";
            this.btnCard.UseVisualStyleBackColor = false;
            // 
            // btnCash
            // 
            this.btnCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(248)))), ((int)(((byte)(243)))));
            this.btnCash.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(139)))), ((int)(((byte)(72)))));
            this.btnCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(63)))));
            this.btnCash.Location = new System.Drawing.Point(10, 31);
            this.btnCash.Name = "btnCash";
            this.btnCash.Size = new System.Drawing.Size(112, 58);
            this.btnCash.TabIndex = 1;
            this.btnCash.Text = "Cash  ✓";
            this.btnCash.UseVisualStyleBackColor = false;
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentMethod.Location = new System.Drawing.Point(10, 10);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(126, 20);
            this.lblPaymentMethod.TabIndex = 0;
            this.lblPaymentMethod.Text = "Payment method";
            // 
            // pnlCustomer
            // 
            this.pnlCustomer.BackColor = System.Drawing.Color.White;
            this.pnlCustomer.Controls.Add(this.lblCustomerPays);
            this.pnlCustomer.Controls.Add(this.txtCustomerPays);
            this.pnlCustomer.Controls.Add(this.btn1000k);
            this.pnlCustomer.Controls.Add(this.btn500k);
            this.pnlCustomer.Controls.Add(this.btn200k);
            this.pnlCustomer.Controls.Add(this.btn100k);
            this.pnlCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCustomer.Location = new System.Drawing.Point(0, 210);
            this.pnlCustomer.Name = "pnlCustomer";
            this.pnlCustomer.Size = new System.Drawing.Size(483, 107);
            this.pnlCustomer.TabIndex = 3;
            // 
            // lblCustomerPays
            // 
            this.lblCustomerPays.AutoSize = true;
            this.lblCustomerPays.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomerPays.Location = new System.Drawing.Point(10, 7);
            this.lblCustomerPays.Name = "lblCustomerPays";
            this.lblCustomerPays.Size = new System.Drawing.Size(109, 20);
            this.lblCustomerPays.TabIndex = 0;
            this.lblCustomerPays.Text = "Customer pays";
            // 
            // txtCustomerPays
            // 
            this.txtCustomerPays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustomerPays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustomerPays.Location = new System.Drawing.Point(10, 29);
            this.txtCustomerPays.Name = "txtCustomerPays";
            this.txtCustomerPays.Size = new System.Drawing.Size(350, 27);
            this.txtCustomerPays.TabIndex = 1;
            this.txtCustomerPays.Text = "₫ 500,000";
            // 
            // btn1000k
            // 
            this.btn1000k.Location = new System.Drawing.Point(277, 67);
            this.btn1000k.Name = "btn1000k";
            this.btn1000k.Size = new System.Drawing.Size(83, 24);
            this.btn1000k.TabIndex = 5;
            this.btn1000k.Text = "₫1000k";
            this.btn1000k.UseVisualStyleBackColor = true;
            // 
            // btn500k
            // 
            this.btn500k.Location = new System.Drawing.Point(188, 67);
            this.btn500k.Name = "btn500k";
            this.btn500k.Size = new System.Drawing.Size(83, 24);
            this.btn500k.TabIndex = 4;
            this.btn500k.Text = "₫500k";
            this.btn500k.UseVisualStyleBackColor = true;
            // 
            // btn200k
            // 
            this.btn200k.Location = new System.Drawing.Point(99, 67);
            this.btn200k.Name = "btn200k";
            this.btn200k.Size = new System.Drawing.Size(83, 24);
            this.btn200k.TabIndex = 3;
            this.btn200k.Text = "₫200k";
            this.btn200k.UseVisualStyleBackColor = true;
            // 
            // btn100k
            // 
            this.btn100k.Location = new System.Drawing.Point(10, 67);
            this.btn100k.Name = "btn100k";
            this.btn100k.Size = new System.Drawing.Size(83, 24);
            this.btn100k.TabIndex = 2;
            this.btn100k.Text = "₫100k";
            this.btn100k.UseVisualStyleBackColor = true;
            // 
            // pnlChange
            // 
            this.pnlChange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.pnlChange.Controls.Add(this.lblChangeDue);
            this.pnlChange.Controls.Add(this.lblChangeCaption);
            this.pnlChange.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChange.Location = new System.Drawing.Point(0, 317);
            this.pnlChange.Name = "pnlChange";
            this.pnlChange.Size = new System.Drawing.Size(483, 40);
            this.pnlChange.TabIndex = 4;
            // 
            // lblChangeDue
            // 
            this.lblChangeDue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblChangeDue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblChangeDue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(116)))), ((int)(((byte)(63)))));
            this.lblChangeDue.Location = new System.Drawing.Point(277, 8);
            this.lblChangeDue.Name = "lblChangeDue";
            this.lblChangeDue.Size = new System.Drawing.Size(176, 23);
            this.lblChangeDue.TabIndex = 1;
            this.lblChangeDue.Text = "₫0";
            this.lblChangeDue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblChangeCaption
            // 
            this.lblChangeCaption.AutoSize = true;
            this.lblChangeCaption.Location = new System.Drawing.Point(10, 13);
            this.lblChangeCaption.Name = "lblChangeCaption";
            this.lblChangeCaption.Size = new System.Drawing.Size(88, 20);
            this.lblChangeCaption.TabIndex = 0;
            this.lblChangeCaption.Text = "Change due";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Controls.Add(this.btnCompletePayment);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 469);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(483, 64);
            this.pnlFooter.TabIndex = 5;
            // 
            // btnCompletePayment
            // 
            this.btnCompletePayment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCompletePayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(132)))), ((int)(((byte)(68)))));
            this.btnCompletePayment.FlatAppearance.BorderSize = 0;
            this.btnCompletePayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompletePayment.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCompletePayment.ForeColor = System.Drawing.Color.White;
            this.btnCompletePayment.Location = new System.Drawing.Point(333, 10);
            this.btnCompletePayment.Name = "btnCompletePayment";
            this.btnCompletePayment.Size = new System.Drawing.Size(120, 34);
            this.btnCompletePayment.TabIndex = 1;
            this.btnCompletePayment.Text = "Complete payment";
            this.btnCompletePayment.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(258, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(68, 34);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // FrmPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(483, 533);
            this.Controls.Add(this.pnlChange);
            this.Controls.Add(this.pnlCustomer);
            this.Controls.Add(this.pnlMethods);
            this.Controls.Add(this.pnlTotal);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Payment";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTotal.ResumeLayout(false);
            this.pnlTotal.PerformLayout();
            this.pnlMethods.ResumeLayout(false);
            this.pnlMethods.PerformLayout();
            this.pnlCustomer.ResumeLayout(false);
            this.pnlCustomer.PerformLayout();
            this.pnlChange.ResumeLayout(false);
            this.pnlChange.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlTotal;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Panel pnlMethods;
        private System.Windows.Forms.Button btnBankQR;
        private System.Windows.Forms.Button btnCard;
        private System.Windows.Forms.Button btnCash;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.Panel pnlCustomer;
        private System.Windows.Forms.Label lblCustomerPays;
        private System.Windows.Forms.TextBox txtCustomerPays;
        private System.Windows.Forms.Button btn1000k;
        private System.Windows.Forms.Button btn500k;
        private System.Windows.Forms.Button btn200k;
        private System.Windows.Forms.Button btn100k;
        private System.Windows.Forms.Panel pnlChange;
        private System.Windows.Forms.Label lblChangeDue;
        private System.Windows.Forms.Label lblChangeCaption;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnCompletePayment;
        private System.Windows.Forms.Button btnCancel;
    }
}

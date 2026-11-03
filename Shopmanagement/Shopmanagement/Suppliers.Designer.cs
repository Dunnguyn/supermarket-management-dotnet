namespace Shopmanagement
{
    partial class Suppliers
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Panel pnlContent;

        private System.Windows.Forms.Label lblLogoMark;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblOperations;
        private System.Windows.Forms.Label lblManagement;
        private System.Windows.Forms.Label lblSystem;
        private System.Windows.Forms.Label lblUserInitials;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Label lblProducts;
        private System.Windows.Forms.TextBox txtSearchSupplier;

        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Button btnNotifications;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAddSupplier;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblNavNotifications = new System.Windows.Forms.Label();
            this.lblNavUsers = new System.Windows.Forms.Label();
            this.lblLogoMark = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblOperations = new System.Windows.Forms.Label();
            this.lblProducts = new System.Windows.Forms.Label();
            this.lblManagement = new System.Windows.Forms.Label();
            this.lblSystem = new System.Windows.Forms.Label();
            this.lblUserInitials = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.btnNotifications = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.txtSearchSupplier = new System.Windows.Forms.TextBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnAddSupplier = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblSuppliers = new System.Windows.Forms.Label();
            this.lblPOS = new System.Windows.Forms.Label();
            this.lblDashboard = new System.Windows.Forms.Label();
            this.lblSales = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(43)))), ((int)(((byte)(29)))));
            this.pnlSidebar.Controls.Add(this.lblSales);
            this.pnlSidebar.Controls.Add(this.lblPOS);
            this.pnlSidebar.Controls.Add(this.lblDashboard);
            this.pnlSidebar.Controls.Add(this.lblSuppliers);
            this.pnlSidebar.Controls.Add(this.lblNavNotifications);
            this.pnlSidebar.Controls.Add(this.lblNavUsers);
            this.pnlSidebar.Controls.Add(this.lblLogoMark);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblBrandSub);
            this.pnlSidebar.Controls.Add(this.lblOperations);
            this.pnlSidebar.Controls.Add(this.lblProducts);
            this.pnlSidebar.Controls.Add(this.lblManagement);
            this.pnlSidebar.Controls.Add(this.lblSystem);
            this.pnlSidebar.Controls.Add(this.lblUserInitials);
            this.pnlSidebar.Controls.Add(this.lblUserName);
            this.pnlSidebar.Controls.Add(this.lblUserRole);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(194, 780);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblNavNotifications
            // 
            this.lblNavNotifications.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNavNotifications.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(232)))), ((int)(((byte)(222)))));
            this.lblNavNotifications.Location = new System.Drawing.Point(13, 496);
            this.lblNavNotifications.Name = "lblNavNotifications";
            this.lblNavNotifications.Size = new System.Drawing.Size(165, 30);
            this.lblNavNotifications.TabIndex = 20;
            this.lblNavNotifications.Text = "♧   Notifications   ";
            // 
            // lblNavUsers
            // 
            this.lblNavUsers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNavUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(232)))), ((int)(((byte)(222)))));
            this.lblNavUsers.Location = new System.Drawing.Point(20, 401);
            this.lblNavUsers.Name = "lblNavUsers";
            this.lblNavUsers.Size = new System.Drawing.Size(160, 30);
            this.lblNavUsers.TabIndex = 18;
            this.lblNavUsers.Text = "♙   Users";
            // 
            // lblLogoMark
            // 
            this.lblLogoMark.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(218)))), ((int)(((byte)(84)))));
            this.lblLogoMark.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogoMark.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(43)))), ((int)(((byte)(29)))));
            this.lblLogoMark.Location = new System.Drawing.Point(18, 20);
            this.lblLogoMark.Name = "lblLogoMark";
            this.lblLogoMark.Size = new System.Drawing.Size(31, 31);
            this.lblLogoMark.TabIndex = 0;
            this.lblLogoMark.Text = "W";
            this.lblLogoMark.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(57, 20);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(125, 20);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "Greenshelf";
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(194)))), ((int)(((byte)(177)))));
            this.lblBrandSub.Location = new System.Drawing.Point(58, 40);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(125, 15);
            this.lblBrandSub.TabIndex = 2;
            this.lblBrandSub.Text = "Retail Management";
            // 
            // lblOperations
            // 
            this.lblOperations.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblOperations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(159)))), ((int)(((byte)(127)))));
            this.lblOperations.Location = new System.Drawing.Point(21, 158);
            this.lblOperations.Name = "lblOperations";
            this.lblOperations.Size = new System.Drawing.Size(160, 18);
            this.lblOperations.TabIndex = 6;
            this.lblOperations.Text = "OPERATIONS";
            // 
            // lblProducts
            // 
            this.lblProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(43)))), ((int)(((byte)(29)))));
            this.lblProducts.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(208)))), ((int)(((byte)(197)))));
            this.lblProducts.Location = new System.Drawing.Point(22, 188);
            this.lblProducts.Name = "lblProducts";
            this.lblProducts.Size = new System.Drawing.Size(160, 24);
            this.lblProducts.TabIndex = 7;
            this.lblProducts.Text = "◇  Products";
            this.lblProducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblManagement
            // 
            this.lblManagement.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(159)))), ((int)(((byte)(127)))));
            this.lblManagement.Location = new System.Drawing.Point(21, 338);
            this.lblManagement.Name = "lblManagement";
            this.lblManagement.Size = new System.Drawing.Size(160, 18);
            this.lblManagement.TabIndex = 11;
            this.lblManagement.Text = "MANAGEMENT";
            // 
            // lblSystem
            // 
            this.lblSystem.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(159)))), ((int)(((byte)(127)))));
            this.lblSystem.Location = new System.Drawing.Point(21, 478);
            this.lblSystem.Name = "lblSystem";
            this.lblSystem.Size = new System.Drawing.Size(160, 18);
            this.lblSystem.TabIndex = 15;
            this.lblSystem.Text = "SYSTEM";
            // 
            // lblUserInitials
            // 
            this.lblUserInitials.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(239)))), ((int)(((byte)(225)))));
            this.lblUserInitials.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblUserInitials.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblUserInitials.Location = new System.Drawing.Point(17, 727);
            this.lblUserInitials.Name = "lblUserInitials";
            this.lblUserInitials.Size = new System.Drawing.Size(29, 29);
            this.lblUserInitials.TabIndex = 4;
            this.lblUserInitials.Text = "AN";
            this.lblUserInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUserName
            // 
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(51, 730);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(130, 18);
            this.lblUserName.TabIndex = 5;
            this.lblUserName.Text = "An Nguyen";
            // 
            // lblUserRole
            // 
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(194)))), ((int)(((byte)(177)))));
            this.lblUserRole.Location = new System.Drawing.Point(51, 746);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(130, 18);
            this.lblUserRole.TabIndex = 6;
            this.lblUserRole.Text = "Administrator";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.White;
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.lblPageTitle);
            this.pnlTopBar.Controls.Add(this.btnNotifications);
            this.pnlTopBar.Controls.Add(this.btnHelp);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(194, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1346, 60);
            this.pnlTopBar.TabIndex = 1;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(124)))), ((int)(((byte)(113)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(30, 13);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(129, 13);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Operations  /  Suppliers";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(43)))), ((int)(((byte)(34)))));
            this.lblPageTitle.Location = new System.Drawing.Point(29, 29);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(81, 21);
            this.lblPageTitle.TabIndex = 1;
            this.lblPageTitle.Text = "Suppliers";
            // 
            // btnNotifications
            // 
            this.btnNotifications.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNotifications.BackColor = System.Drawing.Color.White;
            this.btnNotifications.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(225)))), ((int)(((byte)(219)))));
            this.btnNotifications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotifications.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnNotifications.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(65)))), ((int)(((byte)(54)))));
            this.btnNotifications.Location = new System.Drawing.Point(1240, 15);
            this.btnNotifications.Name = "btnNotifications";
            this.btnNotifications.Size = new System.Drawing.Size(36, 30);
            this.btnNotifications.TabIndex = 3;
            this.btnNotifications.Text = "🔔";
            this.btnNotifications.UseVisualStyleBackColor = false;
            // 
            // btnHelp
            // 
            this.btnHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHelp.BackColor = System.Drawing.Color.White;
            this.btnHelp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(225)))), ((int)(((byte)(219)))));
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnHelp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(65)))), ((int)(((byte)(54)))));
            this.btnHelp.Location = new System.Drawing.Point(1285, 15);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(36, 30);
            this.btnHelp.TabIndex = 4;
            this.btnHelp.Text = "?";
            this.btnHelp.UseVisualStyleBackColor = false;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.pnlContent.Controls.Add(this.dataGridView1);
            this.pnlContent.Controls.Add(this.txtSearchSupplier);
            this.pnlContent.Controls.Add(this.btnExport);
            this.pnlContent.Controls.Add(this.btnAddSupplier);
            this.pnlContent.Controls.Add(this.btnDelete);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(194, 60);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(30, 20, 30, 25);
            this.pnlContent.Size = new System.Drawing.Size(1346, 720);
            this.pnlContent.TabIndex = 2;
            // 
            // txtSearchSupplier
            // 
            this.txtSearchSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchSupplier.ForeColor = System.Drawing.Color.Gray;
            this.txtSearchSupplier.Location = new System.Drawing.Point(35, 14);
            this.txtSearchSupplier.Name = "txtSearchSupplier";
            this.txtSearchSupplier.Size = new System.Drawing.Size(260, 23);
            this.txtSearchSupplier.TabIndex = 0;
            this.txtSearchSupplier.Text = "Search name, SKU or barcode...";
            // 
            // btnExport
            // 
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(225)))), ((int)(((byte)(219)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(65)))), ((int)(((byte)(54)))));
            this.btnExport.Location = new System.Drawing.Point(1019, 14);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(83, 30);
            this.btnExport.TabIndex = 1;
            this.btnExport.Text = "↓  Export";
            this.btnExport.UseVisualStyleBackColor = false;
            // 
            // btnAddSupplier
            // 
            this.btnAddSupplier.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnAddSupplier.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(225)))), ((int)(((byte)(219)))));
            this.btnAddSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSupplier.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnAddSupplier.ForeColor = System.Drawing.Color.White;
            this.btnAddSupplier.Location = new System.Drawing.Point(1215, 15);
            this.btnAddSupplier.Name = "btnAddSupplier";
            this.btnAddSupplier.Size = new System.Drawing.Size(98, 30);
            this.btnAddSupplier.TabIndex = 3;
            this.btnAddSupplier.Text = "+  Add supplier";
            this.btnAddSupplier.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(225)))), ((int)(((byte)(219)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.btnDelete.Location = new System.Drawing.Point(1118, 14);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(83, 30);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "×  Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(35, 60);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1278, 272);
            this.dataGridView1.TabIndex = 4;
            // 
            // lblSuppliers
            // 
            this.lblSuppliers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSuppliers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblSuppliers.Location = new System.Drawing.Point(22, 223);
            this.lblSuppliers.Name = "lblSuppliers";
            this.lblSuppliers.Size = new System.Drawing.Size(141, 28);
            this.lblSuppliers.TabIndex = 21;
            this.lblSuppliers.Text = "▣   Suppliers";
            this.lblSuppliers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPOS
            // 
            this.lblPOS.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPOS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblPOS.Location = new System.Drawing.Point(20, 109);
            this.lblPOS.Name = "lblPOS";
            this.lblPOS.Size = new System.Drawing.Size(141, 28);
            this.lblPOS.TabIndex = 23;
            this.lblPOS.Text = "🛒   Point of Sale";
            this.lblPOS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDashboard
            // 
            this.lblDashboard.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblDashboard.Location = new System.Drawing.Point(20, 77);
            this.lblDashboard.Name = "lblDashboard";
            this.lblDashboard.Size = new System.Drawing.Size(141, 28);
            this.lblDashboard.TabIndex = 22;
            this.lblDashboard.Text = "▦   Dashboard";
            this.lblDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSales
            // 
            this.lblSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblSales.Location = new System.Drawing.Point(22, 373);
            this.lblSales.Name = "lblSales";
            this.lblSales.Size = new System.Drawing.Size(141, 28);
            this.lblSales.TabIndex = 24;
            this.lblSales.Text = "♧   Sales";
            // 
            // Suppliers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1540, 780);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "Suppliers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Greenshelf - Suppliers";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblNavUsers;
        private System.Windows.Forms.Label lblNavNotifications;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblSuppliers;
        private System.Windows.Forms.Label lblPOS;
        private System.Windows.Forms.Label lblDashboard;
        private System.Windows.Forms.Label lblSales;
    }
}
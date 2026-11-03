namespace Shopmanagement
{
    partial class POS
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblLogoMark;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblBrandSubtitle;
        private System.Windows.Forms.FlowLayoutPanel pnlNavigation;
        private System.Windows.Forms.Panel pnlSidebarUser;
        private System.Windows.Forms.Label lblUserAvatar;
        private System.Windows.Forms.Label lblSidebarUserName;
        private System.Windows.Forms.Label lblSidebarRole;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlTopbar;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Button btnNotifications;
        private System.Windows.Forms.Panel pnlWorkspace;
        private System.Windows.Forms.Panel pnlProductArea;
        private System.Windows.Forms.Panel pnlSearchRow;
        private System.Windows.Forms.TextBox txtProductSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnBarcode;
        private System.Windows.Forms.FlowLayoutPanel pnlCategories;
        private System.Windows.Forms.Button btnCategoryAll;
        private System.Windows.Forms.Button btnCategoryFood;
        private System.Windows.Forms.Button btnCategoryBeverages;
        private System.Windows.Forms.Button btnCategoryHousehold;
        private System.Windows.Forms.Button btnCategoryDairy;
        private System.Windows.Forms.Button btnCategorySnacks;
        private System.Windows.Forms.Button btnAddSelected;
        private System.Windows.Forms.Panel pnlOrder;
        private System.Windows.Forms.Panel pnlOrderHeader;
        private System.Windows.Forms.Label lblOrderTitle;
        private System.Windows.Forms.Button btnClearCart;
        private System.Windows.Forms.Panel pnlCartHost;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Panel pnlCartActions;
        private System.Windows.Forms.Button btnDecrease;
        private System.Windows.Forms.Button btnIncrease;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Label lblCartCount;
        private System.Windows.Forms.Panel pnlOrderFooter;
        private System.Windows.Forms.TableLayoutPanel tlpTotals;
        private System.Windows.Forms.Label lblSubtotalCaption;
        private System.Windows.Forms.Label lblSubtotalValue;
        private System.Windows.Forms.Label lblDiscountCaption;
        private System.Windows.Forms.Button btnAddDiscount;
        private System.Windows.Forms.Label lblTaxCaption;
        private System.Windows.Forms.Label lblTaxValue;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Button btnPayment;
        private System.Windows.Forms.Button btnHold;
        private System.Windows.Forms.Button btnClearBottom;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavPOS;
        private System.Windows.Forms.Button btnNavProducts;
        private System.Windows.Forms.Button btnNavStockIn;
        private System.Windows.Forms.Button btnNavUsers;
        private System.Windows.Forms.Button btnNavNotifications;
        private System.Windows.Forms.Label lblOperations;
        private System.Windows.Forms.Label lblManagement;
        private System.Windows.Forms.Label lblSystem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlNavigation = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavPOS = new System.Windows.Forms.Button();
            this.lblOperations = new System.Windows.Forms.Label();
            this.btnNavProducts = new System.Windows.Forms.Button();
            this.lblSuppliers = new System.Windows.Forms.Label();
            this.btnNavStockIn = new System.Windows.Forms.Button();
            this.lblManagement = new System.Windows.Forms.Label();
            this.lblSales = new System.Windows.Forms.Label();
            this.btnNavUsers = new System.Windows.Forms.Button();
            this.lblSystem = new System.Windows.Forms.Label();
            this.btnNavNotifications = new System.Windows.Forms.Button();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblLogoMark = new System.Windows.Forms.Label();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.lblBrandSubtitle = new System.Windows.Forms.Label();
            this.pnlSidebarUser = new System.Windows.Forms.Panel();
            this.lblSidebarUserName = new System.Windows.Forms.Label();
            this.lblSidebarRole = new System.Windows.Forms.Label();
            this.lblUserAvatar = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlWorkspace = new System.Windows.Forms.Panel();
            this.pnlProductArea = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnlCategories = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCategoryAll = new System.Windows.Forms.Button();
            this.btnCategoryFood = new System.Windows.Forms.Button();
            this.btnCategoryBeverages = new System.Windows.Forms.Button();
            this.btnCategoryHousehold = new System.Windows.Forms.Button();
            this.btnCategoryDairy = new System.Windows.Forms.Button();
            this.btnCategorySnacks = new System.Windows.Forms.Button();
            this.pnlSearchRow = new System.Windows.Forms.Panel();
            this.txtProductSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnBarcode = new System.Windows.Forms.Button();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.pnlCartHost = new System.Windows.Forms.Panel();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.pnlCartActions = new System.Windows.Forms.Panel();
            this.lblCartCount = new System.Windows.Forms.Label();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.btnIncrease = new System.Windows.Forms.Button();
            this.btnDecrease = new System.Windows.Forms.Button();
            this.pnlOrderFooter = new System.Windows.Forms.Panel();
            this.tlpTotals = new System.Windows.Forms.TableLayoutPanel();
            this.lblSubtotalCaption = new System.Windows.Forms.Label();
            this.lblSubtotalValue = new System.Windows.Forms.Label();
            this.lblDiscountCaption = new System.Windows.Forms.Label();
            this.btnAddDiscount = new System.Windows.Forms.Button();
            this.lblTaxCaption = new System.Windows.Forms.Label();
            this.lblTaxValue = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.btnPayment = new System.Windows.Forms.Button();
            this.btnHold = new System.Windows.Forms.Button();
            this.btnClearBottom = new System.Windows.Forms.Button();
            this.pnlOrderHeader = new System.Windows.Forms.Panel();
            this.lblOrderTitle = new System.Windows.Forms.Label();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.pnlTopbar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.btnNotifications = new System.Windows.Forms.Button();
            this.btnAddSelected = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.pnlNavigation.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.pnlSidebarUser.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlWorkspace.SuspendLayout();
            this.pnlProductArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlCategories.SuspendLayout();
            this.pnlSearchRow.SuspendLayout();
            this.pnlOrder.SuspendLayout();
            this.pnlCartHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.pnlCartActions.SuspendLayout();
            this.pnlOrderFooter.SuspendLayout();
            this.tlpTotals.SuspendLayout();
            this.pnlOrderHeader.SuspendLayout();
            this.pnlTopbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.pnlSidebar.Controls.Add(this.pnlNavigation);
            this.pnlSidebar.Controls.Add(this.pnlBrand);
            this.pnlSidebar.Controls.Add(this.pnlSidebarUser);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(253, 1009);
            this.pnlSidebar.TabIndex = 0;
            // 
            // pnlNavigation
            // 
            this.pnlNavigation.AutoScroll = true;
            this.pnlNavigation.Controls.Add(this.btnNavDashboard);
            this.pnlNavigation.Controls.Add(this.btnNavPOS);
            this.pnlNavigation.Controls.Add(this.lblOperations);
            this.pnlNavigation.Controls.Add(this.btnNavProducts);
            this.pnlNavigation.Controls.Add(this.lblSuppliers);
            this.pnlNavigation.Controls.Add(this.btnNavStockIn);
            this.pnlNavigation.Controls.Add(this.lblManagement);
            this.pnlNavigation.Controls.Add(this.lblSales);
            this.pnlNavigation.Controls.Add(this.btnNavUsers);
            this.pnlNavigation.Controls.Add(this.lblSystem);
            this.pnlNavigation.Controls.Add(this.btnNavNotifications);
            this.pnlNavigation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNavigation.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlNavigation.Location = new System.Drawing.Point(0, 81);
            this.pnlNavigation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlNavigation.Name = "pnlNavigation";
            this.pnlNavigation.Padding = new System.Windows.Forms.Padding(11, 12, 11, 10);
            this.pnlNavigation.Size = new System.Drawing.Size(253, 842);
            this.pnlNavigation.TabIndex = 0;
            this.pnlNavigation.WrapContents = false;
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(232)))), ((int)(((byte)(222)))));
            this.btnNavDashboard.Location = new System.Drawing.Point(11, 14);
            this.btnNavDashboard.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(227, 42);
            this.btnNavDashboard.TabIndex = 0;
            this.btnNavDashboard.Text = "▦   Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            // 
            // btnNavPOS
            // 
            this.btnNavPOS.BackColor = System.Drawing.Color.Transparent;
            this.btnNavPOS.FlatAppearance.BorderSize = 0;
            this.btnNavPOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPOS.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnNavPOS.ForeColor = System.Drawing.Color.White;
            this.btnNavPOS.Location = new System.Drawing.Point(11, 60);
            this.btnNavPOS.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnNavPOS.Name = "btnNavPOS";
            this.btnNavPOS.Size = new System.Drawing.Size(227, 42);
            this.btnNavPOS.TabIndex = 1;
            this.btnNavPOS.Text = "🛒   Point of Sale";
            this.btnNavPOS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPOS.UseVisualStyleBackColor = false;
            // 
            // lblOperations
            // 
            this.lblOperations.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblOperations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(158)))), ((int)(((byte)(130)))));
            this.lblOperations.Location = new System.Drawing.Point(16, 121);
            this.lblOperations.Margin = new System.Windows.Forms.Padding(5, 17, 0, 4);
            this.lblOperations.Name = "lblOperations";
            this.lblOperations.Size = new System.Drawing.Size(213, 21);
            this.lblOperations.TabIndex = 2;
            this.lblOperations.Text = "OPERATIONS";
            // 
            // btnNavProducts
            // 
            this.btnNavProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.btnNavProducts.FlatAppearance.BorderSize = 0;
            this.btnNavProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavProducts.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnNavProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(232)))), ((int)(((byte)(222)))));
            this.btnNavProducts.Location = new System.Drawing.Point(11, 148);
            this.btnNavProducts.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnNavProducts.Name = "btnNavProducts";
            this.btnNavProducts.Size = new System.Drawing.Size(227, 42);
            this.btnNavProducts.TabIndex = 3;
            this.btnNavProducts.Text = "◇   Products";
            this.btnNavProducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavProducts.UseVisualStyleBackColor = false;
            // 
            // lblSuppliers
            // 
            this.lblSuppliers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSuppliers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblSuppliers.Location = new System.Drawing.Point(15, 192);
            this.lblSuppliers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSuppliers.Name = "lblSuppliers";
            this.lblSuppliers.Size = new System.Drawing.Size(188, 34);
            this.lblSuppliers.TabIndex = 14;
            this.lblSuppliers.Text = "▣   Suppliers";
            this.lblSuppliers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnNavStockIn
            // 
            this.btnNavStockIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.btnNavStockIn.FlatAppearance.BorderSize = 0;
            this.btnNavStockIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavStockIn.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnNavStockIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(232)))), ((int)(((byte)(222)))));
            this.btnNavStockIn.Location = new System.Drawing.Point(11, 228);
            this.btnNavStockIn.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnNavStockIn.Name = "btnNavStockIn";
            this.btnNavStockIn.Size = new System.Drawing.Size(227, 42);
            this.btnNavStockIn.TabIndex = 5;
            this.btnNavStockIn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavStockIn.UseVisualStyleBackColor = false;
            // 
            // lblManagement
            // 
            this.lblManagement.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(158)))), ((int)(((byte)(130)))));
            this.lblManagement.Location = new System.Drawing.Point(16, 289);
            this.lblManagement.Margin = new System.Windows.Forms.Padding(5, 17, 0, 4);
            this.lblManagement.Name = "lblManagement";
            this.lblManagement.Size = new System.Drawing.Size(213, 21);
            this.lblManagement.TabIndex = 7;
            this.lblManagement.Text = "MANAGEMENT";
            // 
            // lblSales
            // 
            this.lblSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblSales.Location = new System.Drawing.Point(15, 314);
            this.lblSales.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSales.Name = "lblSales";
            this.lblSales.Size = new System.Drawing.Size(188, 34);
            this.lblSales.TabIndex = 13;
            this.lblSales.Text = "♧   Sales";
            // 
            // btnNavUsers
            // 
            this.btnNavUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.btnNavUsers.FlatAppearance.BorderSize = 0;
            this.btnNavUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavUsers.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnNavUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(232)))), ((int)(((byte)(222)))));
            this.btnNavUsers.Location = new System.Drawing.Point(11, 350);
            this.btnNavUsers.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnNavUsers.Name = "btnNavUsers";
            this.btnNavUsers.Size = new System.Drawing.Size(227, 42);
            this.btnNavUsers.TabIndex = 9;
            this.btnNavUsers.Text = "♙   Users";
            this.btnNavUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavUsers.UseVisualStyleBackColor = false;
            // 
            // lblSystem
            // 
            this.lblSystem.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(158)))), ((int)(((byte)(130)))));
            this.lblSystem.Location = new System.Drawing.Point(16, 411);
            this.lblSystem.Margin = new System.Windows.Forms.Padding(5, 17, 0, 4);
            this.lblSystem.Name = "lblSystem";
            this.lblSystem.Size = new System.Drawing.Size(213, 21);
            this.lblSystem.TabIndex = 11;
            this.lblSystem.Text = "SYSTEM";
            // 
            // btnNavNotifications
            // 
            this.btnNavNotifications.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.btnNavNotifications.FlatAppearance.BorderSize = 0;
            this.btnNavNotifications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavNotifications.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnNavNotifications.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(232)))), ((int)(((byte)(222)))));
            this.btnNavNotifications.Location = new System.Drawing.Point(11, 438);
            this.btnNavNotifications.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnNavNotifications.Name = "btnNavNotifications";
            this.btnNavNotifications.Size = new System.Drawing.Size(227, 42);
            this.btnNavNotifications.TabIndex = 12;
            this.btnNavNotifications.Text = "♧   Notifications     ";
            this.btnNavNotifications.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavNotifications.UseVisualStyleBackColor = false;
            // 
            // pnlBrand
            // 
            this.pnlBrand.Controls.Add(this.lblLogoMark);
            this.pnlBrand.Controls.Add(this.lblBrandName);
            this.pnlBrand.Controls.Add(this.lblBrandSubtitle);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(253, 81);
            this.pnlBrand.TabIndex = 1;
            // 
            // lblLogoMark
            // 
            this.lblLogoMark.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(211)))), ((int)(((byte)(76)))));
            this.lblLogoMark.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblLogoMark.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.lblLogoMark.Location = new System.Drawing.Point(17, 16);
            this.lblLogoMark.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogoMark.Name = "lblLogoMark";
            this.lblLogoMark.Size = new System.Drawing.Size(41, 38);
            this.lblLogoMark.TabIndex = 0;
            this.lblLogoMark.Text = "W";
            this.lblLogoMark.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBrandName
            // 
            this.lblBrandName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBrandName.ForeColor = System.Drawing.Color.White;
            this.lblBrandName.Location = new System.Drawing.Point(68, 14);
            this.lblBrandName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(168, 26);
            this.lblBrandName.TabIndex = 1;
            this.lblBrandName.Text = "Greenshelf";
            // 
            // lblBrandSubtitle
            // 
            this.lblBrandSubtitle.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblBrandSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(202)))), ((int)(((byte)(187)))));
            this.lblBrandSubtitle.Location = new System.Drawing.Point(68, 39);
            this.lblBrandSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrandSubtitle.Name = "lblBrandSubtitle";
            this.lblBrandSubtitle.Size = new System.Drawing.Size(168, 22);
            this.lblBrandSubtitle.TabIndex = 2;
            this.lblBrandSubtitle.Text = "Retail Management";
            // 
            // pnlSidebarUser
            // 
            this.pnlSidebarUser.Controls.Add(this.lblSidebarUserName);
            this.pnlSidebarUser.Controls.Add(this.lblSidebarRole);
            this.pnlSidebarUser.Controls.Add(this.lblUserAvatar);
            this.pnlSidebarUser.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarUser.Location = new System.Drawing.Point(0, 923);
            this.pnlSidebarUser.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSidebarUser.Name = "pnlSidebarUser";
            this.pnlSidebarUser.Size = new System.Drawing.Size(253, 86);
            this.pnlSidebarUser.TabIndex = 2;
            // 
            // lblSidebarUserName
            // 
            this.lblSidebarUserName.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSidebarUserName.ForeColor = System.Drawing.Color.White;
            this.lblSidebarUserName.Location = new System.Drawing.Point(63, 18);
            this.lblSidebarUserName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSidebarUserName.Name = "lblSidebarUserName";
            this.lblSidebarUserName.Size = new System.Drawing.Size(167, 21);
            this.lblSidebarUserName.TabIndex = 1;
            this.lblSidebarUserName.Text = "An Nguyen";
            // 
            // lblSidebarRole
            // 
            this.lblSidebarRole.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblSidebarRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(202)))), ((int)(((byte)(187)))));
            this.lblSidebarRole.Location = new System.Drawing.Point(63, 39);
            this.lblSidebarRole.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSidebarRole.Name = "lblSidebarRole";
            this.lblSidebarRole.Size = new System.Drawing.Size(167, 20);
            this.lblSidebarRole.TabIndex = 2;
            this.lblSidebarRole.Text = "Administrator";
            // 
            // lblUserAvatar
            // 
            this.lblUserAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(239)))), ((int)(((byte)(225)))));
            this.lblUserAvatar.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblUserAvatar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(105)))), ((int)(((byte)(58)))));
            this.lblUserAvatar.Location = new System.Drawing.Point(15, 21);
            this.lblUserAvatar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserAvatar.Name = "lblUserAvatar";
            this.lblUserAvatar.Size = new System.Drawing.Size(37, 34);
            this.lblUserAvatar.TabIndex = 0;
            this.lblUserAvatar.Text = "AN";
            this.lblUserAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlWorkspace);
            this.pnlMain.Controls.Add(this.pnlTopbar);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(253, 0);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1667, 1009);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlWorkspace
            // 
            this.pnlWorkspace.Controls.Add(this.pnlProductArea);
            this.pnlWorkspace.Controls.Add(this.pnlOrder);
            this.pnlWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWorkspace.Location = new System.Drawing.Point(0, 73);
            this.pnlWorkspace.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlWorkspace.Name = "pnlWorkspace";
            this.pnlWorkspace.Size = new System.Drawing.Size(1667, 936);
            this.pnlWorkspace.TabIndex = 0;
            // 
            // pnlProductArea
            // 
            this.pnlProductArea.Controls.Add(this.dataGridView1);
            this.pnlProductArea.Controls.Add(this.pnlCategories);
            this.pnlProductArea.Controls.Add(this.pnlSearchRow);
            this.pnlProductArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProductArea.Location = new System.Drawing.Point(0, 0);
            this.pnlProductArea.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlProductArea.Name = "pnlProductArea";
            this.pnlProductArea.Padding = new System.Windows.Forms.Padding(21, 17, 21, 15);
            this.pnlProductArea.Size = new System.Drawing.Size(1244, 936);
            this.pnlProductArea.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(21, 130);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(1200, 758);
            this.dataGridView1.TabIndex = 3;
            // 
            // pnlCategories
            // 
            this.pnlCategories.Controls.Add(this.btnCategoryAll);
            this.pnlCategories.Controls.Add(this.btnCategoryFood);
            this.pnlCategories.Controls.Add(this.btnCategoryBeverages);
            this.pnlCategories.Controls.Add(this.btnCategoryHousehold);
            this.pnlCategories.Controls.Add(this.btnCategoryDairy);
            this.pnlCategories.Controls.Add(this.btnCategorySnacks);
            this.pnlCategories.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCategories.Location = new System.Drawing.Point(21, 71);
            this.pnlCategories.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCategories.Name = "pnlCategories";
            this.pnlCategories.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.pnlCategories.Size = new System.Drawing.Size(1202, 52);
            this.pnlCategories.TabIndex = 1;
            this.pnlCategories.WrapContents = false;
            // 
            // btnCategoryAll
            // 
            this.btnCategoryAll.BackColor = System.Drawing.Color.White;
            this.btnCategoryAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnCategoryAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryAll.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnCategoryAll.ForeColor = System.Drawing.Color.Black;
            this.btnCategoryAll.Location = new System.Drawing.Point(0, 5);
            this.btnCategoryAll.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            this.btnCategoryAll.Name = "btnCategoryAll";
            this.btnCategoryAll.Size = new System.Drawing.Size(77, 34);
            this.btnCategoryAll.TabIndex = 0;
            this.btnCategoryAll.Tag = "All";
            this.btnCategoryAll.Text = "All";
            this.btnCategoryAll.UseVisualStyleBackColor = false;
            // 
            // btnCategoryFood
            // 
            this.btnCategoryFood.BackColor = System.Drawing.Color.White;
            this.btnCategoryFood.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnCategoryFood.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryFood.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnCategoryFood.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(83)))), ((int)(((byte)(75)))));
            this.btnCategoryFood.Location = new System.Drawing.Point(84, 5);
            this.btnCategoryFood.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            this.btnCategoryFood.Name = "btnCategoryFood";
            this.btnCategoryFood.Size = new System.Drawing.Size(77, 34);
            this.btnCategoryFood.TabIndex = 1;
            this.btnCategoryFood.Tag = "Food";
            this.btnCategoryFood.Text = "Food";
            this.btnCategoryFood.UseVisualStyleBackColor = false;
            // 
            // btnCategoryBeverages
            // 
            this.btnCategoryBeverages.BackColor = System.Drawing.Color.White;
            this.btnCategoryBeverages.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnCategoryBeverages.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryBeverages.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnCategoryBeverages.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(83)))), ((int)(((byte)(75)))));
            this.btnCategoryBeverages.Location = new System.Drawing.Point(168, 5);
            this.btnCategoryBeverages.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            this.btnCategoryBeverages.Name = "btnCategoryBeverages";
            this.btnCategoryBeverages.Size = new System.Drawing.Size(101, 34);
            this.btnCategoryBeverages.TabIndex = 2;
            this.btnCategoryBeverages.Tag = "Beverages";
            this.btnCategoryBeverages.Text = "Beverages";
            this.btnCategoryBeverages.UseVisualStyleBackColor = false;
            // 
            // btnCategoryHousehold
            // 
            this.btnCategoryHousehold.BackColor = System.Drawing.Color.White;
            this.btnCategoryHousehold.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnCategoryHousehold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryHousehold.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnCategoryHousehold.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(83)))), ((int)(((byte)(75)))));
            this.btnCategoryHousehold.Location = new System.Drawing.Point(276, 5);
            this.btnCategoryHousehold.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            this.btnCategoryHousehold.Name = "btnCategoryHousehold";
            this.btnCategoryHousehold.Size = new System.Drawing.Size(101, 34);
            this.btnCategoryHousehold.TabIndex = 3;
            this.btnCategoryHousehold.Tag = "Household";
            this.btnCategoryHousehold.Text = "Household";
            this.btnCategoryHousehold.UseVisualStyleBackColor = false;
            // 
            // btnCategoryDairy
            // 
            this.btnCategoryDairy.BackColor = System.Drawing.Color.White;
            this.btnCategoryDairy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnCategoryDairy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryDairy.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnCategoryDairy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(83)))), ((int)(((byte)(75)))));
            this.btnCategoryDairy.Location = new System.Drawing.Point(384, 5);
            this.btnCategoryDairy.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            this.btnCategoryDairy.Name = "btnCategoryDairy";
            this.btnCategoryDairy.Size = new System.Drawing.Size(77, 34);
            this.btnCategoryDairy.TabIndex = 4;
            this.btnCategoryDairy.Tag = "Dairy";
            this.btnCategoryDairy.Text = "Dairy";
            this.btnCategoryDairy.UseVisualStyleBackColor = false;
            // 
            // btnCategorySnacks
            // 
            this.btnCategorySnacks.BackColor = System.Drawing.Color.White;
            this.btnCategorySnacks.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnCategorySnacks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategorySnacks.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnCategorySnacks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(83)))), ((int)(((byte)(75)))));
            this.btnCategorySnacks.Location = new System.Drawing.Point(468, 5);
            this.btnCategorySnacks.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            this.btnCategorySnacks.Name = "btnCategorySnacks";
            this.btnCategorySnacks.Size = new System.Drawing.Size(77, 34);
            this.btnCategorySnacks.TabIndex = 5;
            this.btnCategorySnacks.Tag = "Snacks";
            this.btnCategorySnacks.Text = "Snacks";
            this.btnCategorySnacks.UseVisualStyleBackColor = false;
            // 
            // pnlSearchRow
            // 
            this.pnlSearchRow.Controls.Add(this.txtProductSearch);
            this.pnlSearchRow.Controls.Add(this.btnSearch);
            this.pnlSearchRow.Controls.Add(this.btnBarcode);
            this.pnlSearchRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchRow.Location = new System.Drawing.Point(21, 17);
            this.pnlSearchRow.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSearchRow.Name = "pnlSearchRow";
            this.pnlSearchRow.Size = new System.Drawing.Size(1202, 54);
            this.pnlSearchRow.TabIndex = 2;
            // 
            // txtProductSearch
            // 
            this.txtProductSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtProductSearch.Location = new System.Drawing.Point(0, 2);
            this.txtProductSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtProductSearch.Name = "txtProductSearch";
            this.txtProductSearch.Size = new System.Drawing.Size(1587, 27);
            this.txtProductSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.Location = new System.Drawing.Point(1599, 0);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(1, 37);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search";
            this.btnSearch.Visible = false;
            // 
            // btnBarcode
            // 
            this.btnBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBarcode.BackColor = System.Drawing.Color.White;
            this.btnBarcode.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(226)))), ((int)(((byte)(221)))));
            this.btnBarcode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBarcode.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnBarcode.Location = new System.Drawing.Point(1607, 0);
            this.btnBarcode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBarcode.Name = "btnBarcode";
            this.btnBarcode.Size = new System.Drawing.Size(141, 39);
            this.btnBarcode.TabIndex = 2;
            this.btnBarcode.Text = "▥  Scan barcode";
            this.btnBarcode.UseVisualStyleBackColor = false;
            // 
            // pnlOrder
            // 
            this.pnlOrder.BackColor = System.Drawing.Color.White;
            this.pnlOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrder.Controls.Add(this.pnlCartHost);
            this.pnlOrder.Controls.Add(this.pnlCartActions);
            this.pnlOrder.Controls.Add(this.pnlOrderFooter);
            this.pnlOrder.Controls.Add(this.pnlOrderHeader);
            this.pnlOrder.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlOrder.Location = new System.Drawing.Point(1244, 0);
            this.pnlOrder.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Size = new System.Drawing.Size(423, 936);
            this.pnlOrder.TabIndex = 1;
            // 
            // pnlCartHost
            // 
            this.pnlCartHost.Controls.Add(this.dgvCart);
            this.pnlCartHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCartHost.Location = new System.Drawing.Point(0, 74);
            this.pnlCartHost.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCartHost.Name = "pnlCartHost";
            this.pnlCartHost.Padding = new System.Windows.Forms.Padding(11, 0, 11, 0);
            this.pnlCartHost.Size = new System.Drawing.Size(421, 535);
            this.pnlCartHost.TabIndex = 0;
            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.AllowUserToResizeRows = false;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCart.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCart.ColumnHeadersHeight = 28;
            this.dgvCart.ColumnHeadersVisible = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(246)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(50)))), ((int)(((byte)(36)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCart.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.EnableHeadersVisualStyles = false;
            this.dgvCart.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(236)))), ((int)(((byte)(233)))));
            this.dgvCart.Location = new System.Drawing.Point(11, 0);
            this.dgvCart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvCart.MultiSelect = false;
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.RowHeadersWidth = 51;
            this.dgvCart.RowTemplate.Height = 48;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(399, 535);
            this.dgvCart.TabIndex = 0;
            // 
            // pnlCartActions
            // 
            this.pnlCartActions.Controls.Add(this.lblCartCount);
            this.pnlCartActions.Controls.Add(this.btnRemoveItem);
            this.pnlCartActions.Controls.Add(this.btnIncrease);
            this.pnlCartActions.Controls.Add(this.btnDecrease);
            this.pnlCartActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCartActions.Location = new System.Drawing.Point(0, 609);
            this.pnlCartActions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCartActions.Name = "pnlCartActions";
            this.pnlCartActions.Padding = new System.Windows.Forms.Padding(11, 5, 11, 5);
            this.pnlCartActions.Size = new System.Drawing.Size(421, 54);
            this.pnlCartActions.TabIndex = 1;
            // 
            // lblCartCount
            // 
            this.lblCartCount.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCartCount.Location = new System.Drawing.Point(16, 15);
            this.lblCartCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartCount.Name = "lblCartCount";
            this.lblCartCount.Size = new System.Drawing.Size(73, 22);
            this.lblCartCount.TabIndex = 0;
            this.lblCartCount.Text = "0 items";
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemoveItem.Location = new System.Drawing.Point(491, 7);
            this.btnRemoveItem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(60, 34);
            this.btnRemoveItem.TabIndex = 1;
            this.btnRemoveItem.Text = "Del";
            // 
            // btnIncrease
            // 
            this.btnIncrease.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIncrease.Location = new System.Drawing.Point(435, 7);
            this.btnIncrease.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnIncrease.Name = "btnIncrease";
            this.btnIncrease.Size = new System.Drawing.Size(37, 34);
            this.btnIncrease.TabIndex = 2;
            this.btnIncrease.Text = "+";
            // 
            // btnDecrease
            // 
            this.btnDecrease.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDecrease.Location = new System.Drawing.Point(392, 7);
            this.btnDecrease.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDecrease.Name = "btnDecrease";
            this.btnDecrease.Size = new System.Drawing.Size(37, 34);
            this.btnDecrease.TabIndex = 3;
            this.btnDecrease.Text = "−";
            // 
            // pnlOrderFooter
            // 
            this.pnlOrderFooter.BackColor = System.Drawing.Color.White;
            this.pnlOrderFooter.Controls.Add(this.tlpTotals);
            this.pnlOrderFooter.Controls.Add(this.btnPayment);
            this.pnlOrderFooter.Controls.Add(this.btnHold);
            this.pnlOrderFooter.Controls.Add(this.btnClearBottom);
            this.pnlOrderFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlOrderFooter.Location = new System.Drawing.Point(0, 663);
            this.pnlOrderFooter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlOrderFooter.Name = "pnlOrderFooter";
            this.pnlOrderFooter.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlOrderFooter.Size = new System.Drawing.Size(421, 271);
            this.pnlOrderFooter.TabIndex = 2;
            // 
            // tlpTotals
            // 
            this.tlpTotals.ColumnCount = 2;
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTotals.Controls.Add(this.lblSubtotalCaption, 0, 0);
            this.tlpTotals.Controls.Add(this.lblSubtotalValue, 1, 0);
            this.tlpTotals.Controls.Add(this.lblDiscountCaption, 0, 1);
            this.tlpTotals.Controls.Add(this.btnAddDiscount, 1, 1);
            this.tlpTotals.Controls.Add(this.lblTaxCaption, 0, 2);
            this.tlpTotals.Controls.Add(this.lblTaxValue, 1, 2);
            this.tlpTotals.Controls.Add(this.lblTotalCaption, 0, 3);
            this.tlpTotals.Controls.Add(this.lblTotalValue, 1, 3);
            this.tlpTotals.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTotals.Location = new System.Drawing.Point(16, 10);
            this.tlpTotals.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tlpTotals.Name = "tlpTotals";
            this.tlpTotals.RowCount = 4;
            this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tlpTotals.Size = new System.Drawing.Size(389, 144);
            this.tlpTotals.TabIndex = 0;
            // 
            // lblSubtotalCaption
            // 
            this.lblSubtotalCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtotalCaption.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSubtotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(129)))), ((int)(((byte)(118)))));
            this.lblSubtotalCaption.Location = new System.Drawing.Point(4, 0);
            this.lblSubtotalCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtotalCaption.Name = "lblSubtotalCaption";
            this.lblSubtotalCaption.Size = new System.Drawing.Size(186, 31);
            this.lblSubtotalCaption.TabIndex = 0;
            this.lblSubtotalCaption.Text = "Subtotal";
            this.lblSubtotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtotalValue
            // 
            this.lblSubtotalValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtotalValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(43)))), ((int)(((byte)(34)))));
            this.lblSubtotalValue.Location = new System.Drawing.Point(198, 0);
            this.lblSubtotalValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtotalValue.Name = "lblSubtotalValue";
            this.lblSubtotalValue.Size = new System.Drawing.Size(187, 31);
            this.lblSubtotalValue.TabIndex = 1;
            this.lblSubtotalValue.Text = "0 đ";
            this.lblSubtotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiscountCaption
            // 
            this.lblDiscountCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscountCaption.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDiscountCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(129)))), ((int)(((byte)(118)))));
            this.lblDiscountCaption.Location = new System.Drawing.Point(4, 31);
            this.lblDiscountCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDiscountCaption.Name = "lblDiscountCaption";
            this.lblDiscountCaption.Size = new System.Drawing.Size(186, 31);
            this.lblDiscountCaption.TabIndex = 2;
            this.lblDiscountCaption.Text = "Discount";
            this.lblDiscountCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnAddDiscount
            // 
            this.btnAddDiscount.FlatAppearance.BorderSize = 0;
            this.btnAddDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDiscount.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.btnAddDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(126)))), ((int)(((byte)(65)))));
            this.btnAddDiscount.Location = new System.Drawing.Point(198, 35);
            this.btnAddDiscount.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddDiscount.Name = "btnAddDiscount";
            this.btnAddDiscount.Size = new System.Drawing.Size(100, 23);
            this.btnAddDiscount.TabIndex = 3;
            this.btnAddDiscount.Text = "+ Add discount";
            this.btnAddDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTaxCaption
            // 
            this.lblTaxCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTaxCaption.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTaxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(129)))), ((int)(((byte)(118)))));
            this.lblTaxCaption.Location = new System.Drawing.Point(4, 62);
            this.lblTaxCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTaxCaption.Name = "lblTaxCaption";
            this.lblTaxCaption.Size = new System.Drawing.Size(186, 31);
            this.lblTaxCaption.TabIndex = 4;
            this.lblTaxCaption.Text = "Tax (0%)";
            this.lblTaxCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTaxValue
            // 
            this.lblTaxValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTaxValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTaxValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(43)))), ((int)(((byte)(34)))));
            this.lblTaxValue.Location = new System.Drawing.Point(198, 62);
            this.lblTaxValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTaxValue.Name = "lblTaxValue";
            this.lblTaxValue.Size = new System.Drawing.Size(187, 31);
            this.lblTaxValue.TabIndex = 5;
            this.lblTaxValue.Text = "0 đ";
            this.lblTaxValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(43)))), ((int)(((byte)(34)))));
            this.lblTotalCaption.Location = new System.Drawing.Point(4, 93);
            this.lblTotalCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(186, 52);
            this.lblTotalCaption.TabIndex = 6;
            this.lblTotalCaption.Text = "Total";
            this.lblTotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(126)))), ((int)(((byte)(62)))));
            this.lblTotalValue.Location = new System.Drawing.Point(198, 93);
            this.lblTotalValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(187, 52);
            this.lblTotalValue.TabIndex = 7;
            this.lblTotalValue.Text = "0 đ";
            this.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnPayment
            // 
            this.btnPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(132)))), ((int)(((byte)(66)))));
            this.btnPayment.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnPayment.FlatAppearance.BorderSize = 0;
            this.btnPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPayment.ForeColor = System.Drawing.Color.White;
            this.btnPayment.Location = new System.Drawing.Point(16, 146);
            this.btnPayment.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.Size = new System.Drawing.Size(389, 49);
            this.btnPayment.TabIndex = 1;
            this.btnPayment.Text = "Proceed to payment   →";
            this.btnPayment.UseVisualStyleBackColor = false;
            // 
            // btnHold
            // 
            this.btnHold.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnHold.FlatAppearance.BorderSize = 0;
            this.btnHold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHold.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(126)))), ((int)(((byte)(65)))));
            this.btnHold.Location = new System.Drawing.Point(16, 195);
            this.btnHold.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnHold.Name = "btnHold";
            this.btnHold.Size = new System.Drawing.Size(389, 36);
            this.btnHold.TabIndex = 2;
            this.btnHold.Text = "◷  Hold";
            // 
            // btnClearBottom
            // 
            this.btnClearBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnClearBottom.FlatAppearance.BorderSize = 0;
            this.btnClearBottom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearBottom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(126)))), ((int)(((byte)(65)))));
            this.btnClearBottom.Location = new System.Drawing.Point(16, 231);
            this.btnClearBottom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClearBottom.Name = "btnClearBottom";
            this.btnClearBottom.Size = new System.Drawing.Size(389, 30);
            this.btnClearBottom.TabIndex = 3;
            this.btnClearBottom.Text = "Clear cart";
            // 
            // pnlOrderHeader
            // 
            this.pnlOrderHeader.Controls.Add(this.lblOrderTitle);
            this.pnlOrderHeader.Controls.Add(this.btnClearCart);
            this.pnlOrderHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrderHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlOrderHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlOrderHeader.Name = "pnlOrderHeader";
            this.pnlOrderHeader.Size = new System.Drawing.Size(421, 74);
            this.pnlOrderHeader.TabIndex = 3;
            // 
            // lblOrderTitle
            // 
            this.lblOrderTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOrderTitle.Location = new System.Drawing.Point(17, 12);
            this.lblOrderTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOrderTitle.Name = "lblOrderTitle";
            this.lblOrderTitle.Size = new System.Drawing.Size(240, 27);
            this.lblOrderTitle.TabIndex = 0;
            this.lblOrderTitle.Text = "Current order";
            // 
            // btnClearCart
            // 
            this.btnClearCart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Location = new System.Drawing.Point(516, 12);
            this.btnClearCart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(37, 33);
            this.btnClearCart.TabIndex = 2;
            this.btnClearCart.Text = "···";
            // 
            // pnlTopbar
            // 
            this.pnlTopbar.BackColor = System.Drawing.Color.White;
            this.pnlTopbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTopbar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopbar.Controls.Add(this.lblPageTitle);
            this.pnlTopbar.Controls.Add(this.btnNotifications);
            this.pnlTopbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopbar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopbar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTopbar.Name = "pnlTopbar";
            this.pnlTopbar.Size = new System.Drawing.Size(1667, 73);
            this.pnlTopbar.TabIndex = 1;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(148)))), ((int)(((byte)(139)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(27, 9);
            this.lblBreadcrumb.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(333, 20);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Greenshelf / Point of Sale";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(44)))), ((int)(((byte)(36)))));
            this.lblPageTitle.Location = new System.Drawing.Point(27, 31);
            this.lblPageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(333, 31);
            this.lblPageTitle.TabIndex = 1;
            this.lblPageTitle.Text = "Point of Sale";
            // 
            // btnNotifications
            // 
            this.btnNotifications.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNotifications.Location = new System.Drawing.Point(1566, 16);
            this.btnNotifications.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNotifications.Name = "btnNotifications";
            this.btnNotifications.Size = new System.Drawing.Size(41, 37);
            this.btnNotifications.TabIndex = 4;
            this.btnNotifications.Text = "♧";
            this.btnNotifications.UseVisualStyleBackColor = true;
            // 
            // btnAddSelected
            // 
            this.btnAddSelected.Location = new System.Drawing.Point(0, 0);
            this.btnAddSelected.Name = "btnAddSelected";
            this.btnAddSelected.Size = new System.Drawing.Size(75, 23);
            this.btnAddSelected.TabIndex = 0;
            this.btnAddSelected.Visible = false;
            // 
            // POS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1920, 1009);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1487, 826);
            this.Name = "POS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Greenshelf | Point of Sale";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlNavigation.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.pnlSidebarUser.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlWorkspace.ResumeLayout(false);
            this.pnlProductArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlCategories.ResumeLayout(false);
            this.pnlSearchRow.ResumeLayout(false);
            this.pnlSearchRow.PerformLayout();
            this.pnlOrder.ResumeLayout(false);
            this.pnlCartHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.pnlCartActions.ResumeLayout(false);
            this.pnlOrderFooter.ResumeLayout(false);
            this.tlpTotals.ResumeLayout(false);
            this.pnlOrderHeader.ResumeLayout(false);
            this.pnlTopbar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblSales;
        private System.Windows.Forms.Label lblSuppliers;
    }
}

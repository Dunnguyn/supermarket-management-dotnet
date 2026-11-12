namespace Shopmanagement
{
    partial class Product
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar, pnlTopBar, pnlMain, pnlSidebarFooter;
        private System.Windows.Forms.Label lblBrand, lblBrandSub, lblDashboard, lblPOS, lblProducts, lblInventory, lblSuppliers, lblSales, lblUsers, lblSystem, lblSidebarAvatar, lblSidebarUser, lblSidebarRole;
        private System.Windows.Forms.Label lblBreadcrumb, lblTopTitle, lblTopAvatar, lblTopUser, lblTopRole, lblTopArrow, lblProductTotal, lblLowStockTotal;
        private System.Windows.Forms.TextBox txtGlobalSearch;
        private System.Windows.Forms.Button btnHelp, btnBell, btnFloatingHelp;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblLogoMark = new System.Windows.Forms.Label();
            this.pnlSidebarFooter = new System.Windows.Forms.Panel();
            this.lblSidebarAvatar = new System.Windows.Forms.Label();
            this.lblSidebarUser = new System.Windows.Forms.Label();
            this.lblSidebarRole = new System.Windows.Forms.Label();
            this.lblNotifications = new System.Windows.Forms.Label();
            this.lblSystem = new System.Windows.Forms.Label();
            this.lblUsers = new System.Windows.Forms.Label();
            this.lblSales = new System.Windows.Forms.Label();
            this.lblManagement = new System.Windows.Forms.Label();
            this.lblSuppliers = new System.Windows.Forms.Label();
            this.lblInventory = new System.Windows.Forms.Label();
            this.lblProducts = new System.Windows.Forms.Label();
            this.lblOperations = new System.Windows.Forms.Label();
            this.lblPOS = new System.Windows.Forms.Label();
            this.lblDashboard = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblTopTitle = new System.Windows.Forms.Label();
            this.txtGlobalSearch = new System.Windows.Forms.TextBox();
            this.btnHelp = new System.Windows.Forms.Button();
            this.btnBell = new System.Windows.Forms.Button();
            this.lblTopAvatar = new System.Windows.Forms.Label();
            this.lblTopUser = new System.Windows.Forms.Label();
            this.lblTopRole = new System.Windows.Forms.Label();
            this.lblTopArrow = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.btnFloatingHelp = new System.Windows.Forms.Button();
            this.pnlProductCard = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnlPagination = new System.Windows.Forms.Panel();
            this.lblShowing = new System.Windows.Forms.Label();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnPage1 = new System.Windows.Forms.Button();
            this.btnPage2 = new System.Windows.Forms.Button();
            this.btnPage3 = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.pnlTabs = new System.Windows.Forms.Panel();
            this.btnAllProducts = new System.Windows.Forms.Button();
            this.lblAllCount = new System.Windows.Forms.Label();
            this.btnInStock = new System.Windows.Forms.Button();
            this.lblInStockCount = new System.Windows.Forms.Label();
            this.btnLowStock = new System.Windows.Forms.Button();
            this.lblLowStockCount = new System.Windows.Forms.Label();
            this.btnOutOfStock = new System.Windows.Forms.Button();
            this.lblOutOfStockCount = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.txtProductSearch = new System.Windows.Forms.TextBox();
            this.btnFilters = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.lblProductTotal = new System.Windows.Forms.Label();
            this.lblLowStockTotal = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarFooter.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlProductCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlPagination.SuspendLayout();
            this.pnlTabs.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(39)))), ((int)(((byte)(27)))));
            this.pnlSidebar.Controls.Add(this.lblLogoMark);
            this.pnlSidebar.Controls.Add(this.pnlSidebarFooter);
            this.pnlSidebar.Controls.Add(this.lblNotifications);
            this.pnlSidebar.Controls.Add(this.lblSystem);
            this.pnlSidebar.Controls.Add(this.lblUsers);
            this.pnlSidebar.Controls.Add(this.lblSales);
            this.pnlSidebar.Controls.Add(this.lblManagement);
            this.pnlSidebar.Controls.Add(this.lblSuppliers);
            this.pnlSidebar.Controls.Add(this.lblInventory);
            this.pnlSidebar.Controls.Add(this.lblProducts);
            this.pnlSidebar.Controls.Add(this.lblOperations);
            this.pnlSidebar.Controls.Add(this.lblPOS);
            this.pnlSidebar.Controls.Add(this.lblDashboard);
            this.pnlSidebar.Controls.Add(this.lblBrandSub);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(166, 693);
            this.pnlSidebar.TabIndex = 2;
            // 
            // lblLogoMark
            // 
            this.lblLogoMark.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(211)))), ((int)(((byte)(76)))));
            this.lblLogoMark.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblLogoMark.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.lblLogoMark.Location = new System.Drawing.Point(10, 11);
            this.lblLogoMark.Name = "lblLogoMark";
            this.lblLogoMark.Size = new System.Drawing.Size(31, 31);
            this.lblLogoMark.TabIndex = 3;
            this.lblLogoMark.Text = "W";
            this.lblLogoMark.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSidebarFooter
            // 
            this.pnlSidebarFooter.Controls.Add(this.lblSidebarAvatar);
            this.pnlSidebarFooter.Controls.Add(this.lblSidebarUser);
            this.pnlSidebarFooter.Controls.Add(this.lblSidebarRole);
            this.pnlSidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarFooter.Location = new System.Drawing.Point(0, 639);
            this.pnlSidebarFooter.Name = "pnlSidebarFooter";
            this.pnlSidebarFooter.Size = new System.Drawing.Size(166, 54);
            this.pnlSidebarFooter.TabIndex = 0;
            // 
            // lblSidebarAvatar
            // 
            this.lblSidebarAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(240)))), ((int)(((byte)(227)))));
            this.lblSidebarAvatar.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSidebarAvatar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(100)))), ((int)(((byte)(60)))));
            this.lblSidebarAvatar.Location = new System.Drawing.Point(12, 14);
            this.lblSidebarAvatar.Name = "lblSidebarAvatar";
            this.lblSidebarAvatar.Size = new System.Drawing.Size(25, 25);
            this.lblSidebarAvatar.TabIndex = 0;
            this.lblSidebarAvatar.Text = "AN";
            this.lblSidebarAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSidebarUser
            // 
            this.lblSidebarUser.AutoSize = true;
            this.lblSidebarUser.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSidebarUser.ForeColor = System.Drawing.Color.White;
            this.lblSidebarUser.Location = new System.Drawing.Point(44, 11);
            this.lblSidebarUser.Name = "lblSidebarUser";
            this.lblSidebarUser.Size = new System.Drawing.Size(67, 13);
            this.lblSidebarUser.TabIndex = 1;
            this.lblSidebarUser.Text = "An Nguyen";
            // 
            // lblSidebarRole
            // 
            this.lblSidebarRole.AutoSize = true;
            this.lblSidebarRole.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblSidebarRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(199)))), ((int)(((byte)(187)))));
            this.lblSidebarRole.Location = new System.Drawing.Point(44, 27);
            this.lblSidebarRole.Name = "lblSidebarRole";
            this.lblSidebarRole.Size = new System.Drawing.Size(63, 12);
            this.lblSidebarRole.TabIndex = 2;
            this.lblSidebarRole.Text = "Administrator";
            // 
            // lblNotifications
            // 
            this.lblNotifications.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblNotifications.Location = new System.Drawing.Point(15, 422);
            this.lblNotifications.Name = "lblNotifications";
            this.lblNotifications.Size = new System.Drawing.Size(141, 28);
            this.lblNotifications.TabIndex = 2;
            this.lblNotifications.Text = "♧   Notifications";
            // 
            // lblSystem
            // 
            this.lblSystem.AutoSize = true;
            this.lblSystem.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblSystem.Location = new System.Drawing.Point(17, 398);
            this.lblSystem.Name = "lblSystem";
            this.lblSystem.Size = new System.Drawing.Size(51, 13);
            this.lblSystem.TabIndex = 3;
            this.lblSystem.Text = "SYSTEM";
            // 
            // lblUsers
            // 
            this.lblUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblUsers.Location = new System.Drawing.Point(15, 326);
            this.lblUsers.Name = "lblUsers";
            this.lblUsers.Size = new System.Drawing.Size(141, 28);
            this.lblUsers.TabIndex = 5;
            this.lblUsers.Text = "♙   Users";
            // 
            // lblSales
            // 
            this.lblSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblSales.Location = new System.Drawing.Point(15, 295);
            this.lblSales.Name = "lblSales";
            this.lblSales.Size = new System.Drawing.Size(141, 28);
            this.lblSales.TabIndex = 6;
            this.lblSales.Text = "♧   Sales";
            // 
            // lblManagement
            // 
            this.lblManagement.AutoSize = true;
            this.lblManagement.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblManagement.Location = new System.Drawing.Point(5, 271);
            this.lblManagement.Name = "lblManagement";
            this.lblManagement.Size = new System.Drawing.Size(84, 13);
            this.lblManagement.TabIndex = 7;
            this.lblManagement.Text = "MANAGEMENT";
            // 
            // lblSuppliers
            // 
            this.lblSuppliers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblSuppliers.Location = new System.Drawing.Point(15, 208);
            this.lblSuppliers.Name = "lblSuppliers";
            this.lblSuppliers.Size = new System.Drawing.Size(141, 28);
            this.lblSuppliers.TabIndex = 8;
            this.lblSuppliers.Text = "▣   Suppliers";
            // 
            // lblInventory
            // 
            this.lblInventory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblInventory.Location = new System.Drawing.Point(15, 180);
            this.lblInventory.Name = "lblInventory";
            this.lblInventory.Size = new System.Drawing.Size(141, 28);
            this.lblInventory.TabIndex = 10;
            this.lblInventory.Text = "▱   Inventory";
            // 
            // lblProducts
            // 
            this.lblProducts.BackColor = System.Drawing.Color.Transparent;
            this.lblProducts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProducts.ForeColor = System.Drawing.Color.White;
            this.lblProducts.Location = new System.Drawing.Point(5, 152);
            this.lblProducts.Name = "lblProducts";
            this.lblProducts.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblProducts.Size = new System.Drawing.Size(141, 28);
            this.lblProducts.TabIndex = 11;
            this.lblProducts.Text = "⬡   Products";
            // 
            // lblOperations
            // 
            this.lblOperations.AutoSize = true;
            this.lblOperations.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblOperations.Location = new System.Drawing.Point(12, 126);
            this.lblOperations.Name = "lblOperations";
            this.lblOperations.Size = new System.Drawing.Size(77, 13);
            this.lblOperations.TabIndex = 12;
            this.lblOperations.Text = "OPERATIONS";
            // 
            // lblPOS
            // 
            this.lblPOS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblPOS.Location = new System.Drawing.Point(15, 94);
            this.lblPOS.Name = "lblPOS";
            this.lblPOS.Size = new System.Drawing.Size(141, 28);
            this.lblPOS.TabIndex = 13;
            this.lblPOS.Text = "🛒   Point of Sale";
            // 
            // lblDashboard
            // 
            this.lblDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblDashboard.Location = new System.Drawing.Point(15, 62);
            this.lblDashboard.Name = "lblDashboard";
            this.lblDashboard.Size = new System.Drawing.Size(141, 28);
            this.lblDashboard.TabIndex = 14;
            this.lblDashboard.Text = "▦   Dashboard";
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.AutoSize = true;
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(199)))), ((int)(((byte)(187)))));
            this.lblBrandSub.Location = new System.Drawing.Point(48, 30);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(90, 12);
            this.lblBrandSub.TabIndex = 15;
            this.lblBrandSub.Text = "Retail Management";
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(48, 15);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(80, 19);
            this.lblBrand.TabIndex = 16;
            this.lblBrand.Text = "Greenshelf";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.White;
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.lblTopTitle);
            this.pnlTopBar.Controls.Add(this.txtGlobalSearch);
            this.pnlTopBar.Controls.Add(this.btnHelp);
            this.pnlTopBar.Controls.Add(this.btnBell);
            this.pnlTopBar.Controls.Add(this.lblTopAvatar);
            this.pnlTopBar.Controls.Add(this.lblTopUser);
            this.pnlTopBar.Controls.Add(this.lblTopRole);
            this.pnlTopBar.Controls.Add(this.lblTopArrow);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(166, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1186, 54);
            this.pnlTopBar.TabIndex = 1;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(151)))), ((int)(((byte)(143)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(65, 9);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(100, 12);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Greenshelf / Products";
            // 
            // lblTopTitle
            // 
            this.lblTopTitle.AutoSize = true;
            this.lblTopTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTopTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(45)))), ((int)(((byte)(36)))));
            this.lblTopTitle.Location = new System.Drawing.Point(63, 26);
            this.lblTopTitle.Name = "lblTopTitle";
            this.lblTopTitle.Size = new System.Drawing.Size(68, 19);
            this.lblTopTitle.TabIndex = 1;
            this.lblTopTitle.Text = "Products";
            // 
            // txtGlobalSearch
            // 
            this.txtGlobalSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGlobalSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(249)))));
            this.txtGlobalSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGlobalSearch.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.txtGlobalSearch.ForeColor = System.Drawing.Color.Gray;
            this.txtGlobalSearch.Location = new System.Drawing.Point(1841, 14);
            this.txtGlobalSearch.Name = "txtGlobalSearch";
            this.txtGlobalSearch.Size = new System.Drawing.Size(178, 22);
            this.txtGlobalSearch.TabIndex = 2;
            this.txtGlobalSearch.Text = "⌕  Search anything...";
            // 
            // btnHelp
            // 
            this.btnHelp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.Location = new System.Drawing.Point(1090, 13);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(27, 27);
            this.btnHelp.TabIndex = 3;
            this.btnHelp.Text = "?";
            // 
            // btnBell
            // 
            this.btnBell.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnBell.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBell.Location = new System.Drawing.Point(1123, 13);
            this.btnBell.Name = "btnBell";
            this.btnBell.Size = new System.Drawing.Size(27, 27);
            this.btnBell.TabIndex = 4;
            this.btnBell.Text = "♧";
            // 
            // lblTopAvatar
            // 
            this.lblTopAvatar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTopAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(240)))), ((int)(((byte)(227)))));
            this.lblTopAvatar.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblTopAvatar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(100)))), ((int)(((byte)(60)))));
            this.lblTopAvatar.Location = new System.Drawing.Point(2095, 15);
            this.lblTopAvatar.Name = "lblTopAvatar";
            this.lblTopAvatar.Size = new System.Drawing.Size(24, 24);
            this.lblTopAvatar.TabIndex = 5;
            this.lblTopAvatar.Text = "AN";
            this.lblTopAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTopUser
            // 
            this.lblTopUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTopUser.AutoSize = true;
            this.lblTopUser.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTopUser.Location = new System.Drawing.Point(2125, 15);
            this.lblTopUser.Name = "lblTopUser";
            this.lblTopUser.Size = new System.Drawing.Size(67, 13);
            this.lblTopUser.TabIndex = 6;
            this.lblTopUser.Text = "An Nguyen";
            // 
            // lblTopRole
            // 
            this.lblTopRole.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTopRole.AutoSize = true;
            this.lblTopRole.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblTopRole.ForeColor = System.Drawing.Color.Gray;
            this.lblTopRole.Location = new System.Drawing.Point(2125, 29);
            this.lblTopRole.Name = "lblTopRole";
            this.lblTopRole.Size = new System.Drawing.Size(63, 12);
            this.lblTopRole.TabIndex = 7;
            this.lblTopRole.Text = "Administrator";
            // 
            // lblTopArrow
            // 
            this.lblTopArrow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTopArrow.AutoSize = true;
            this.lblTopArrow.Location = new System.Drawing.Point(2194, 20);
            this.lblTopArrow.Name = "lblTopArrow";
            this.lblTopArrow.Size = new System.Drawing.Size(15, 13);
            this.lblTopArrow.TabIndex = 8;
            this.lblTopArrow.Text = "⌄";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.pnlMain.Controls.Add(this.btnFloatingHelp);
            this.pnlMain.Controls.Add(this.pnlProductCard);
            this.pnlMain.Controls.Add(this.lblProductTotal);
            this.pnlMain.Controls.Add(this.lblLowStockTotal);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(166, 54);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1186, 639);
            this.pnlMain.TabIndex = 0;
            // 
            // btnFloatingHelp
            // 
            this.btnFloatingHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFloatingHelp.BackColor = System.Drawing.Color.White;
            this.btnFloatingHelp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(232)))));
            this.btnFloatingHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFloatingHelp.Location = new System.Drawing.Point(2112, 1147);
            this.btnFloatingHelp.Name = "btnFloatingHelp";
            this.btnFloatingHelp.Size = new System.Drawing.Size(26, 26);
            this.btnFloatingHelp.TabIndex = 0;
            this.btnFloatingHelp.Text = "?";
            this.btnFloatingHelp.UseVisualStyleBackColor = false;
            // 
            // pnlProductCard
            // 
            this.pnlProductCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProductCard.BackColor = System.Drawing.Color.White;
            this.pnlProductCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProductCard.Controls.Add(this.dataGridView1);
            this.pnlProductCard.Controls.Add(this.pnlPagination);
            this.pnlProductCard.Controls.Add(this.pnlTabs);
            this.pnlProductCard.Controls.Add(this.pnlToolbar);
            this.pnlProductCard.Location = new System.Drawing.Point(55, 71);
            this.pnlProductCard.Name = "pnlProductCard";
            this.pnlProductCard.Size = new System.Drawing.Size(2121, 395);
            this.pnlProductCard.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(11, 91);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1107, 255);
            this.dataGridView1.TabIndex = 4;
            // 
            // pnlPagination
            // 
            this.pnlPagination.Controls.Add(this.lblShowing);
            this.pnlPagination.Controls.Add(this.btnPrevious);
            this.pnlPagination.Controls.Add(this.btnPage1);
            this.pnlPagination.Controls.Add(this.btnPage2);
            this.pnlPagination.Controls.Add(this.btnPage3);
            this.pnlPagination.Controls.Add(this.btnNext);
            this.pnlPagination.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPagination.Location = new System.Drawing.Point(0, 352);
            this.pnlPagination.Name = "pnlPagination";
            this.pnlPagination.Size = new System.Drawing.Size(2119, 41);
            this.pnlPagination.TabIndex = 0;
            // 
            // lblShowing
            // 
            this.lblShowing.AutoSize = true;
            this.lblShowing.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblShowing.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(124)))), ((int)(((byte)(113)))));
            this.lblShowing.Location = new System.Drawing.Point(11, 15);
            this.lblShowing.Name = "lblShowing";
            this.lblShowing.Size = new System.Drawing.Size(97, 12);
            this.lblShowing.TabIndex = 0;
            this.lblShowing.Text = "Showing 1-6 of 1,842";
            // 
            // btnPrevious
            // 
            this.btnPrevious.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.Location = new System.Drawing.Point(897, 10);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(69, 23);
            this.btnPrevious.TabIndex = 1;
            this.btnPrevious.Text = "Previous";
            // 
            // btnPage1
            // 
            this.btnPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(132)))), ((int)(((byte)(65)))));
            this.btnPage1.FlatAppearance.BorderSize = 0;
            this.btnPage1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPage1.ForeColor = System.Drawing.Color.White;
            this.btnPage1.Location = new System.Drawing.Point(972, 10);
            this.btnPage1.Name = "btnPage1";
            this.btnPage1.Size = new System.Drawing.Size(21, 23);
            this.btnPage1.TabIndex = 2;
            this.btnPage1.Text = "1";
            this.btnPage1.UseVisualStyleBackColor = false;
            // 
            // btnPage2
            // 
            this.btnPage2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnPage2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPage2.Location = new System.Drawing.Point(997, 10);
            this.btnPage2.Name = "btnPage2";
            this.btnPage2.Size = new System.Drawing.Size(21, 23);
            this.btnPage2.TabIndex = 3;
            this.btnPage2.Text = "2";
            // 
            // btnPage3
            // 
            this.btnPage3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnPage3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPage3.Location = new System.Drawing.Point(1022, 10);
            this.btnPage3.Name = "btnPage3";
            this.btnPage3.Size = new System.Drawing.Size(21, 23);
            this.btnPage3.TabIndex = 4;
            this.btnPage3.Text = "3";
            // 
            // btnNext
            // 
            this.btnNext.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Location = new System.Drawing.Point(1053, 10);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(41, 23);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "Next";
            // 
            // pnlTabs
            // 
            this.pnlTabs.Controls.Add(this.btnAllProducts);
            this.pnlTabs.Controls.Add(this.lblAllCount);
            this.pnlTabs.Controls.Add(this.btnInStock);
            this.pnlTabs.Controls.Add(this.lblInStockCount);
            this.pnlTabs.Controls.Add(this.btnLowStock);
            this.pnlTabs.Controls.Add(this.lblLowStockCount);
            this.pnlTabs.Controls.Add(this.btnOutOfStock);
            this.pnlTabs.Controls.Add(this.lblOutOfStockCount);
            this.pnlTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTabs.Location = new System.Drawing.Point(0, 49);
            this.pnlTabs.Name = "pnlTabs";
            this.pnlTabs.Size = new System.Drawing.Size(2119, 36);
            this.pnlTabs.TabIndex = 2;
            // 
            // btnAllProducts
            // 
            this.btnAllProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(246)))), ((int)(((byte)(237)))));
            this.btnAllProducts.FlatAppearance.BorderSize = 0;
            this.btnAllProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllProducts.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.btnAllProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(133)))), ((int)(((byte)(65)))));
            this.btnAllProducts.Location = new System.Drawing.Point(11, 8);
            this.btnAllProducts.Name = "btnAllProducts";
            this.btnAllProducts.Size = new System.Drawing.Size(82, 22);
            this.btnAllProducts.TabIndex = 0;
            this.btnAllProducts.Text = "All products";
            this.btnAllProducts.UseVisualStyleBackColor = false;
            // 
            // lblAllCount
            // 
            this.lblAllCount.Font = new System.Drawing.Font("Segoe UI", 6.5F, System.Drawing.FontStyle.Bold);
            this.lblAllCount.Location = new System.Drawing.Point(62, 12);
            this.lblAllCount.Name = "lblAllCount";
            this.lblAllCount.Size = new System.Drawing.Size(27, 12);
            this.lblAllCount.TabIndex = 1;
            this.lblAllCount.Text = "1,842";
            this.lblAllCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnInStock
            // 
            this.btnInStock.FlatAppearance.BorderSize = 0;
            this.btnInStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInStock.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.btnInStock.Location = new System.Drawing.Point(99, 8);
            this.btnInStock.Name = "btnInStock";
            this.btnInStock.Size = new System.Drawing.Size(56, 22);
            this.btnInStock.TabIndex = 2;
            this.btnInStock.Text = "In stock";
            // 
            // lblInStockCount
            // 
            this.lblInStockCount.Font = new System.Drawing.Font("Segoe UI", 6.5F);
            this.lblInStockCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(120)))), ((int)(((byte)(110)))));
            this.lblInStockCount.Location = new System.Drawing.Point(135, 12);
            this.lblInStockCount.Name = "lblInStockCount";
            this.lblInStockCount.Size = new System.Drawing.Size(21, 12);
            this.lblInStockCount.TabIndex = 3;
            this.lblInStockCount.Text = "1794";
            // 
            // btnLowStock
            // 
            this.btnLowStock.FlatAppearance.BorderSize = 0;
            this.btnLowStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLowStock.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.btnLowStock.Location = new System.Drawing.Point(163, 8);
            this.btnLowStock.Name = "btnLowStock";
            this.btnLowStock.Size = new System.Drawing.Size(60, 22);
            this.btnLowStock.TabIndex = 4;
            this.btnLowStock.Text = "Low stock";
            // 
            // lblLowStockCount
            // 
            this.lblLowStockCount.Font = new System.Drawing.Font("Segoe UI", 6.5F);
            this.lblLowStockCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(120)))), ((int)(((byte)(110)))));
            this.lblLowStockCount.Location = new System.Drawing.Point(206, 12);
            this.lblLowStockCount.Name = "lblLowStockCount";
            this.lblLowStockCount.Size = new System.Drawing.Size(17, 12);
            this.lblLowStockCount.TabIndex = 5;
            this.lblLowStockCount.Text = "18";
            // 
            // btnOutOfStock
            // 
            this.btnOutOfStock.FlatAppearance.BorderSize = 0;
            this.btnOutOfStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOutOfStock.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.btnOutOfStock.Location = new System.Drawing.Point(231, 8);
            this.btnOutOfStock.Name = "btnOutOfStock";
            this.btnOutOfStock.Size = new System.Drawing.Size(71, 22);
            this.btnOutOfStock.TabIndex = 6;
            this.btnOutOfStock.Text = "Out of stock";
            // 
            // lblOutOfStockCount
            // 
            this.lblOutOfStockCount.Font = new System.Drawing.Font("Segoe UI", 6.5F);
            this.lblOutOfStockCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(120)))), ((int)(((byte)(110)))));
            this.lblOutOfStockCount.Location = new System.Drawing.Point(284, 12);
            this.lblOutOfStockCount.Name = "lblOutOfStockCount";
            this.lblOutOfStockCount.Size = new System.Drawing.Size(17, 12);
            this.lblOutOfStockCount.TabIndex = 7;
            this.lblOutOfStockCount.Text = "30";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Controls.Add(this.txtProductSearch);
            this.pnlToolbar.Controls.Add(this.btnFilters);
            this.pnlToolbar.Controls.Add(this.btnView);
            this.pnlToolbar.Controls.Add(this.btnEdit);
            this.pnlToolbar.Controls.Add(this.btnDelete);
            this.pnlToolbar.Controls.Add(this.btnExport);
            this.pnlToolbar.Controls.Add(this.btnAddProduct);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(2119, 49);
            this.pnlToolbar.TabIndex = 3;
            // 
            // txtProductSearch
            // 
            this.txtProductSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(249)))));
            this.txtProductSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductSearch.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.txtProductSearch.ForeColor = System.Drawing.Color.Gray;
            this.txtProductSearch.Location = new System.Drawing.Point(11, 11);
            this.txtProductSearch.Name = "txtProductSearch";
            this.txtProductSearch.Size = new System.Drawing.Size(222, 22);
            this.txtProductSearch.TabIndex = 0;
            this.txtProductSearch.Text = "⌕  Search name, SKU or barcode...";
            // 
            // btnFilters
            // 
            this.btnFilters.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(223)))));
            this.btnFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilters.Location = new System.Drawing.Point(239, 10);
            this.btnFilters.Name = "btnFilters";
            this.btnFilters.Size = new System.Drawing.Size(62, 27);
            this.btnFilters.TabIndex = 1;
            this.btnFilters.Text = "⚲  Filters";
            // 
            // btnView
            // 
            this.btnView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnView.Enabled = false;
            this.btnView.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(237)))), ((int)(((byte)(234)))));
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(194)))));
            this.btnView.Location = new System.Drawing.Point(2683, 10);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(57, 27);
            this.btnView.TabIndex = 2;
            this.btnView.Text = "◉  View";
            // 
            // btnEdit
            // 
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEdit.Enabled = false;
            this.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(237)))), ((int)(((byte)(234)))));
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(194)))));
            this.btnEdit.Location = new System.Drawing.Point(2746, 10);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(53, 27);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "✎  Edit";
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.Enabled = false;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(237)))), ((int)(((byte)(234)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(200)))), ((int)(((byte)(194)))));
            this.btnDelete.Location = new System.Drawing.Point(2806, 10);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(63, 27);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "▤  Delete";
            // 
            // btnExport
            // 
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.Location = new System.Drawing.Point(2888, 10);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(64, 27);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "↧  Export";
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(132)))), ((int)(((byte)(65)))));
            this.btnAddProduct.FlatAppearance.BorderSize = 0;
            this.btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProduct.ForeColor = System.Drawing.Color.White;
            this.btnAddProduct.Location = new System.Drawing.Point(2957, 10);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(85, 27);
            this.btnAddProduct.TabIndex = 6;
            this.btnAddProduct.Text = "＋  Add product";
            this.btnAddProduct.UseVisualStyleBackColor = false;
            // 
            // lblProductTotal
            // 
            this.lblProductTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblProductTotal.BackColor = System.Drawing.Color.White;
            this.lblProductTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblProductTotal.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblProductTotal.Location = new System.Drawing.Point(2026, 24);
            this.lblProductTotal.Name = "lblProductTotal";
            this.lblProductTotal.Size = new System.Drawing.Size(86, 25);
            this.lblProductTotal.TabIndex = 2;
            this.lblProductTotal.Text = "1,842 total products";
            this.lblProductTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowStockTotal
            // 
            this.lblLowStockTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLowStockTotal.BackColor = System.Drawing.Color.White;
            this.lblLowStockTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLowStockTotal.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblLowStockTotal.Location = new System.Drawing.Point(2116, 24);
            this.lblLowStockTotal.Name = "lblLowStockTotal";
            this.lblLowStockTotal.Size = new System.Drawing.Size(60, 25);
            this.lblLowStockTotal.TabIndex = 3;
            this.lblLowStockTotal.Text = "18 low stock";
            this.lblLowStockTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1352, 693);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1031, 569);
            this.Name = "Product";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Greenshelf - Products";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlSidebarFooter.ResumeLayout(false);
            this.pnlSidebarFooter.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlProductCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlPagination.ResumeLayout(false);
            this.pnlPagination.PerformLayout();
            this.pnlTabs.ResumeLayout(false);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblNotifications;
        private System.Windows.Forms.Label lblManagement;
        private System.Windows.Forms.Label lblOperations;
        private System.Windows.Forms.Panel pnlProductCard;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel pnlPagination;
        private System.Windows.Forms.Label lblShowing;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnPage1;
        private System.Windows.Forms.Button btnPage2;
        private System.Windows.Forms.Button btnPage3;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Panel pnlTabs;
        private System.Windows.Forms.Button btnAllProducts;
        private System.Windows.Forms.Label lblAllCount;
        private System.Windows.Forms.Button btnInStock;
        private System.Windows.Forms.Label lblInStockCount;
        private System.Windows.Forms.Button btnLowStock;
        private System.Windows.Forms.Label lblLowStockCount;
        private System.Windows.Forms.Button btnOutOfStock;
        private System.Windows.Forms.Label lblOutOfStockCount;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.TextBox txtProductSearch;
        private System.Windows.Forms.Button btnFilters;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Label lblLogoMark;
    }
}

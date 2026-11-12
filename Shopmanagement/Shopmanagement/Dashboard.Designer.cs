using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Shopmanagement
{
    partial class Dashboard
    {
        private IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Label lblNavDashboard;
        private System.Windows.Forms.Label lblNavPOS;
        private System.Windows.Forms.Label lblOps;
        private System.Windows.Forms.Label lblNavProducts;
        private System.Windows.Forms.Label lblManagement;
        private System.Windows.Forms.Label lblNavUsers;
        private System.Windows.Forms.Label lblSystem;
        private System.Windows.Forms.Label lblNavNotifications;
        private System.Windows.Forms.Panel pnlSidebarFooter;
        private System.Windows.Forms.Label lblAvatarSide;
        private System.Windows.Forms.Label lblUserSide;
        private System.Windows.Forms.Label lblRoleSide;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Button btnNotifications;
        private System.Windows.Forms.Label lblChevron;
        private System.Windows.Forms.Label lblGreeting;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Label cardRevenueTitle;
        private System.Windows.Forms.Label cardRevenueValue;
        private System.Windows.Forms.Panel cardOrders;
        private System.Windows.Forms.Label cardOrdersTitle;
        private System.Windows.Forms.Label cardOrdersValue;
        private System.Windows.Forms.Panel cardProducts;
        private System.Windows.Forms.Label cardProductsTitle;
        private System.Windows.Forms.Label cardProductsValue;
        private System.Windows.Forms.Panel cardLowStock;
        private System.Windows.Forms.Label cardLowStockTitle;
        private System.Windows.Forms.Label cardLowStockValue;
        private System.Windows.Forms.Panel pnlSales;
        private System.Windows.Forms.Label pnlSalesTitle;
        private System.Windows.Forms.Panel pnlCategory;
        private System.Windows.Forms.Label pnlCategoryTitle;
        private System.Windows.Forms.Label pnlCategorySub;
        private System.Windows.Forms.Panel pnlTopProducts;
        private System.Windows.Forms.Label pnlTopProductsTitle;
        private System.Windows.Forms.Panel pnlLowStock;
        private System.Windows.Forms.Label pnlLowStockTitle;
        private System.Windows.Forms.ComboBox cmbSalesPeriod;
        private System.Windows.Forms.Label lblViewReport;
        private System.Windows.Forms.Label lblViewInventory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblSuppliers = new System.Windows.Forms.Label();
            this.lblSales = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblNavDashboard = new System.Windows.Forms.Label();
            this.lblNavPOS = new System.Windows.Forms.Label();
            this.lblOps = new System.Windows.Forms.Label();
            this.lblNavProducts = new System.Windows.Forms.Label();
            this.lblManagement = new System.Windows.Forms.Label();
            this.lblNavUsers = new System.Windows.Forms.Label();
            this.lblSystem = new System.Windows.Forms.Label();
            this.lblNavNotifications = new System.Windows.Forms.Label();
            this.pnlSidebarFooter = new System.Windows.Forms.Panel();
            this.lblAvatarSide = new System.Windows.Forms.Label();
            this.lblUserSide = new System.Windows.Forms.Label();
            this.lblRoleSide = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.btnNotifications = new System.Windows.Forms.Button();
            this.lblChevron = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblGreeting = new System.Windows.Forms.Label();
            this.cardRevenue = new System.Windows.Forms.Panel();
            this.cardRevenueTitle = new System.Windows.Forms.Label();
            this.cardRevenueValue = new System.Windows.Forms.Label();
            this.cardOrders = new System.Windows.Forms.Panel();
            this.cardOrdersTitle = new System.Windows.Forms.Label();
            this.cardOrdersValue = new System.Windows.Forms.Label();
            this.cardProducts = new System.Windows.Forms.Panel();
            this.cardProductsTitle = new System.Windows.Forms.Label();
            this.cardProductsValue = new System.Windows.Forms.Label();
            this.cardLowStock = new System.Windows.Forms.Panel();
            this.cardLowStockTitle = new System.Windows.Forms.Label();
            this.cardLowStockValue = new System.Windows.Forms.Label();
            this.pnlSales = new System.Windows.Forms.Panel();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlSalesTitle = new System.Windows.Forms.Label();
            this.cmbSalesPeriod = new System.Windows.Forms.ComboBox();
            this.pnlCategory = new System.Windows.Forms.Panel();
            this.chart2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlCategoryTitle = new System.Windows.Forms.Label();
            this.pnlCategorySub = new System.Windows.Forms.Label();
            this.pnlTopProducts = new System.Windows.Forms.Panel();
            this.dataGridViewtopsellingproduct = new System.Windows.Forms.DataGridView();
            this.pnlTopProductsTitle = new System.Windows.Forms.Label();
            this.lblViewReport = new System.Windows.Forms.Label();
            this.pnlLowStock = new System.Windows.Forms.Panel();
            this.dataGridViewlowstockalert = new System.Windows.Forms.DataGridView();
            this.pnlLowStockTitle = new System.Windows.Forms.Label();
            this.lblViewInventory = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarFooter.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.cardOrders.SuspendLayout();
            this.cardProducts.SuspendLayout();
            this.cardLowStock.SuspendLayout();
            this.pnlSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.pnlCategory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart2)).BeginInit();
            this.pnlTopProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewtopsellingproduct)).BeginInit();
            this.pnlLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewlowstockalert)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(43)))), ((int)(((byte)(29)))));
            this.pnlSidebar.Controls.Add(this.lblSuppliers);
            this.pnlSidebar.Controls.Add(this.lblSales);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblBrandSub);
            this.pnlSidebar.Controls.Add(this.lblNavDashboard);
            this.pnlSidebar.Controls.Add(this.lblNavPOS);
            this.pnlSidebar.Controls.Add(this.lblOps);
            this.pnlSidebar.Controls.Add(this.lblNavProducts);
            this.pnlSidebar.Controls.Add(this.lblManagement);
            this.pnlSidebar.Controls.Add(this.lblNavUsers);
            this.pnlSidebar.Controls.Add(this.lblSystem);
            this.pnlSidebar.Controls.Add(this.lblNavNotifications);
            this.pnlSidebar.Controls.Add(this.pnlSidebarFooter);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(196, 780);
            this.pnlSidebar.TabIndex = 2;
            // 
            // lblSuppliers
            // 
            this.lblSuppliers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSuppliers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblSuppliers.Location = new System.Drawing.Point(21, 217);
            this.lblSuppliers.Name = "lblSuppliers";
            this.lblSuppliers.Size = new System.Drawing.Size(141, 28);
            this.lblSuppliers.TabIndex = 20;
            this.lblSuppliers.Text = "▣   Suppliers";
            this.lblSuppliers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSales
            // 
            this.lblSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(232)))), ((int)(((byte)(225)))));
            this.lblSales.Location = new System.Drawing.Point(22, 346);
            this.lblSales.Name = "lblSales";
            this.lblSales.Size = new System.Drawing.Size(141, 28);
            this.lblSales.TabIndex = 19;
            this.lblSales.Text = "♧   Sales";
            // 
            // lblLogo
            // 
            this.lblLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(215)))), ((int)(((byte)(75)))));
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(43)))), ((int)(((byte)(29)))));
            this.lblLogo.Location = new System.Drawing.Point(20, 14);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(31, 31);
            this.lblLogo.TabIndex = 1;
            this.lblLogo.Text = "W";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(58, 13);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(125, 22);
            this.lblBrand.TabIndex = 2;
            this.lblBrand.Text = "Greenshelf";
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(202)))), ((int)(((byte)(185)))));
            this.lblBrandSub.Location = new System.Drawing.Point(58, 33);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(125, 16);
            this.lblBrandSub.TabIndex = 3;
            this.lblBrandSub.Text = "Retail Management";
            // 
            // lblNavDashboard
            // 
            this.lblNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNavDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblNavDashboard.Location = new System.Drawing.Point(22, 73);
            this.lblNavDashboard.Name = "lblNavDashboard";
            this.lblNavDashboard.Size = new System.Drawing.Size(160, 30);
            this.lblNavDashboard.TabIndex = 4;
            this.lblNavDashboard.Text = "▦   Dashboard";
            // 
            // lblNavPOS
            // 
            this.lblNavPOS.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNavPOS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(232)))), ((int)(((byte)(222)))));
            this.lblNavPOS.Location = new System.Drawing.Point(22, 110);
            this.lblNavPOS.Name = "lblNavPOS";
            this.lblNavPOS.Size = new System.Drawing.Size(160, 30);
            this.lblNavPOS.TabIndex = 5;
            this.lblNavPOS.Text = "🛒   Point of Sale";
            // 
            // lblOps
            // 
            this.lblOps.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblOps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(159)))), ((int)(((byte)(125)))));
            this.lblOps.Location = new System.Drawing.Point(22, 153);
            this.lblOps.Name = "lblOps";
            this.lblOps.Size = new System.Drawing.Size(160, 18);
            this.lblOps.TabIndex = 6;
            this.lblOps.Text = "O P E R A T I O N S";
            // 
            // lblNavProducts
            // 
            this.lblNavProducts.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNavProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(232)))), ((int)(((byte)(222)))));
            this.lblNavProducts.Location = new System.Drawing.Point(21, 187);
            this.lblNavProducts.Name = "lblNavProducts";
            this.lblNavProducts.Size = new System.Drawing.Size(160, 30);
            this.lblNavProducts.TabIndex = 7;
            this.lblNavProducts.Text = "⬡   Products";
            // 
            // lblManagement
            // 
            this.lblManagement.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(159)))), ((int)(((byte)(125)))));
            this.lblManagement.Location = new System.Drawing.Point(22, 328);
            this.lblManagement.Name = "lblManagement";
            this.lblManagement.Size = new System.Drawing.Size(160, 18);
            this.lblManagement.TabIndex = 11;
            this.lblManagement.Text = "M A N A G E M E N T";
            // 
            // lblNavUsers
            // 
            this.lblNavUsers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNavUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(232)))), ((int)(((byte)(222)))));
            this.lblNavUsers.Location = new System.Drawing.Point(21, 382);
            this.lblNavUsers.Name = "lblNavUsers";
            this.lblNavUsers.Size = new System.Drawing.Size(160, 30);
            this.lblNavUsers.TabIndex = 13;
            this.lblNavUsers.Text = "♙   Users";
            // 
            // lblSystem
            // 
            this.lblSystem.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(159)))), ((int)(((byte)(125)))));
            this.lblSystem.Location = new System.Drawing.Point(22, 467);
            this.lblSystem.Name = "lblSystem";
            this.lblSystem.Size = new System.Drawing.Size(160, 18);
            this.lblSystem.TabIndex = 15;
            this.lblSystem.Text = "S Y S T E M";
            // 
            // lblNavNotifications
            // 
            this.lblNavNotifications.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNavNotifications.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(232)))), ((int)(((byte)(222)))));
            this.lblNavNotifications.Location = new System.Drawing.Point(22, 488);
            this.lblNavNotifications.Name = "lblNavNotifications";
            this.lblNavNotifications.Size = new System.Drawing.Size(165, 30);
            this.lblNavNotifications.TabIndex = 16;
            this.lblNavNotifications.Text = "♧   Notifications   ";
            // 
            // pnlSidebarFooter
            // 
            this.pnlSidebarFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(43)))), ((int)(((byte)(29)))));
            this.pnlSidebarFooter.Controls.Add(this.lblAvatarSide);
            this.pnlSidebarFooter.Controls.Add(this.lblUserSide);
            this.pnlSidebarFooter.Controls.Add(this.lblRoleSide);
            this.pnlSidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarFooter.Location = new System.Drawing.Point(0, 680);
            this.pnlSidebarFooter.Name = "pnlSidebarFooter";
            this.pnlSidebarFooter.Size = new System.Drawing.Size(196, 100);
            this.pnlSidebarFooter.TabIndex = 18;
            // 
            // lblAvatarSide
            // 
            this.lblAvatarSide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(241)))), ((int)(((byte)(228)))));
            this.lblAvatarSide.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblAvatarSide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblAvatarSide.Location = new System.Drawing.Point(17, 18);
            this.lblAvatarSide.Name = "lblAvatarSide";
            this.lblAvatarSide.Size = new System.Drawing.Size(28, 28);
            this.lblAvatarSide.TabIndex = 0;
            this.lblAvatarSide.Text = "AN";
            this.lblAvatarSide.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUserSide
            // 
            this.lblUserSide.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblUserSide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblUserSide.Location = new System.Drawing.Point(51, 14);
            this.lblUserSide.Name = "lblUserSide";
            this.lblUserSide.Size = new System.Drawing.Size(120, 18);
            this.lblUserSide.TabIndex = 1;
            this.lblUserSide.Text = "An Nguyen";
            // 
            // lblRoleSide
            // 
            this.lblRoleSide.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblRoleSide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(202)))), ((int)(((byte)(185)))));
            this.lblRoleSide.Location = new System.Drawing.Point(51, 32);
            this.lblRoleSide.Name = "lblRoleSide";
            this.lblRoleSide.Size = new System.Drawing.Size(120, 16);
            this.lblRoleSide.TabIndex = 2;
            this.lblRoleSide.Text = "Administrator";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.lblPageTitle);
            this.pnlTopBar.Controls.Add(this.btnNotifications);
            this.pnlTopBar.Controls.Add(this.lblChevron);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(196, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1304, 60);
            this.pnlTopBar.TabIndex = 1;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(132)))), ((int)(((byte)(121)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(21, 7);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(250, 18);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Greenshelf / Dashboard";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(44)))), ((int)(((byte)(36)))));
            this.lblPageTitle.Location = new System.Drawing.Point(21, 25);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(250, 28);
            this.lblPageTitle.TabIndex = 1;
            this.lblPageTitle.Text = "Dashboard";
            // 
            // btnNotifications
            // 
            this.btnNotifications.BackColor = System.Drawing.Color.White;
            this.btnNotifications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotifications.Location = new System.Drawing.Point(1226, 14);
            this.btnNotifications.Name = "btnNotifications";
            this.btnNotifications.Size = new System.Drawing.Size(31, 31);
            this.btnNotifications.TabIndex = 4;
            this.btnNotifications.Text = "♧";
            this.btnNotifications.UseVisualStyleBackColor = false;
            // 
            // lblChevron
            // 
            this.lblChevron.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblChevron.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(132)))), ((int)(((byte)(121)))));
            this.lblChevron.Location = new System.Drawing.Point(1294, 17);
            this.lblChevron.Name = "lblChevron";
            this.lblChevron.Size = new System.Drawing.Size(20, 20);
            this.lblChevron.TabIndex = 8;
            this.lblChevron.Text = "⌄";
            // 
            // pnlContent
            // 
            this.pnlContent.AutoScroll = true;
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.pnlContent.Controls.Add(this.lblGreeting);
            this.pnlContent.Controls.Add(this.cardRevenue);
            this.pnlContent.Controls.Add(this.cardOrders);
            this.pnlContent.Controls.Add(this.cardProducts);
            this.pnlContent.Controls.Add(this.cardLowStock);
            this.pnlContent.Controls.Add(this.pnlSales);
            this.pnlContent.Controls.Add(this.pnlCategory);
            this.pnlContent.Controls.Add(this.pnlTopProducts);
            this.pnlContent.Controls.Add(this.pnlLowStock);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(196, 60);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1304, 720);
            this.pnlContent.TabIndex = 0;
            // 
            // lblGreeting
            // 
            this.lblGreeting.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblGreeting.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(44)))), ((int)(((byte)(36)))));
            this.lblGreeting.Location = new System.Drawing.Point(28, 18);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new System.Drawing.Size(400, 45);
            this.lblGreeting.TabIndex = 0;
            this.lblGreeting.Text = "Good morning";
            // 
            // cardRevenue
            // 
            this.cardRevenue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardRevenue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardRevenue.Controls.Add(this.cardRevenueTitle);
            this.cardRevenue.Controls.Add(this.cardRevenueValue);
            this.cardRevenue.Location = new System.Drawing.Point(28, 83);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Size = new System.Drawing.Size(290, 94);
            this.cardRevenue.TabIndex = 3;
            // 
            // cardRevenueTitle
            // 
            this.cardRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cardRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(132)))), ((int)(((byte)(121)))));
            this.cardRevenueTitle.Location = new System.Drawing.Point(17, 12);
            this.cardRevenueTitle.Name = "cardRevenueTitle";
            this.cardRevenueTitle.Size = new System.Drawing.Size(240, 20);
            this.cardRevenueTitle.TabIndex = 0;
            this.cardRevenueTitle.Text = "Today\'s revenue";
            // 
            // cardRevenueValue
            // 
            this.cardRevenueValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.cardRevenueValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(44)))), ((int)(((byte)(36)))));
            this.cardRevenueValue.Location = new System.Drawing.Point(17, 35);
            this.cardRevenueValue.Name = "cardRevenueValue";
            this.cardRevenueValue.Size = new System.Drawing.Size(255, 30);
            this.cardRevenueValue.TabIndex = 1;
            this.cardRevenueValue.Text = "VND 0";
            // 
            // cardOrders
            // 
            this.cardOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardOrders.Controls.Add(this.cardOrdersTitle);
            this.cardOrders.Controls.Add(this.cardOrdersValue);
            this.cardOrders.Location = new System.Drawing.Point(330, 83);
            this.cardOrders.Name = "cardOrders";
            this.cardOrders.Size = new System.Drawing.Size(290, 94);
            this.cardOrders.TabIndex = 4;
            // 
            // cardOrdersTitle
            // 
            this.cardOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cardOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(132)))), ((int)(((byte)(121)))));
            this.cardOrdersTitle.Location = new System.Drawing.Point(17, 12);
            this.cardOrdersTitle.Name = "cardOrdersTitle";
            this.cardOrdersTitle.Size = new System.Drawing.Size(240, 20);
            this.cardOrdersTitle.TabIndex = 0;
            this.cardOrdersTitle.Text = "Today\'s orders";
            // 
            // cardOrdersValue
            // 
            this.cardOrdersValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.cardOrdersValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(44)))), ((int)(((byte)(36)))));
            this.cardOrdersValue.Location = new System.Drawing.Point(17, 35);
            this.cardOrdersValue.Name = "cardOrdersValue";
            this.cardOrdersValue.Size = new System.Drawing.Size(255, 30);
            this.cardOrdersValue.TabIndex = 1;
            this.cardOrdersValue.Text = "0";
            // 
            // cardProducts
            // 
            this.cardProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardProducts.Controls.Add(this.cardProductsTitle);
            this.cardProducts.Controls.Add(this.cardProductsValue);
            this.cardProducts.Location = new System.Drawing.Point(632, 83);
            this.cardProducts.Name = "cardProducts";
            this.cardProducts.Size = new System.Drawing.Size(290, 94);
            this.cardProducts.TabIndex = 5;
            // 
            // cardProductsTitle
            // 
            this.cardProductsTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cardProductsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(132)))), ((int)(((byte)(121)))));
            this.cardProductsTitle.Location = new System.Drawing.Point(17, 12);
            this.cardProductsTitle.Name = "cardProductsTitle";
            this.cardProductsTitle.Size = new System.Drawing.Size(240, 20);
            this.cardProductsTitle.TabIndex = 0;
            this.cardProductsTitle.Text = "Products in stock";
            // 
            // cardProductsValue
            // 
            this.cardProductsValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.cardProductsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(44)))), ((int)(((byte)(36)))));
            this.cardProductsValue.Location = new System.Drawing.Point(17, 35);
            this.cardProductsValue.Name = "cardProductsValue";
            this.cardProductsValue.Size = new System.Drawing.Size(255, 30);
            this.cardProductsValue.TabIndex = 1;
            this.cardProductsValue.Text = "0";
            // 
            // cardLowStock
            // 
            this.cardLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardLowStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardLowStock.Controls.Add(this.cardLowStockTitle);
            this.cardLowStock.Controls.Add(this.cardLowStockValue);
            this.cardLowStock.Location = new System.Drawing.Point(934, 83);
            this.cardLowStock.Name = "cardLowStock";
            this.cardLowStock.Size = new System.Drawing.Size(290, 94);
            this.cardLowStock.TabIndex = 6;
            // 
            // cardLowStockTitle
            // 
            this.cardLowStockTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cardLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(132)))), ((int)(((byte)(121)))));
            this.cardLowStockTitle.Location = new System.Drawing.Point(17, 12);
            this.cardLowStockTitle.Name = "cardLowStockTitle";
            this.cardLowStockTitle.Size = new System.Drawing.Size(240, 20);
            this.cardLowStockTitle.TabIndex = 0;
            this.cardLowStockTitle.Text = "Low stock items";
            // 
            // cardLowStockValue
            // 
            this.cardLowStockValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.cardLowStockValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(44)))), ((int)(((byte)(36)))));
            this.cardLowStockValue.Location = new System.Drawing.Point(17, 35);
            this.cardLowStockValue.Name = "cardLowStockValue";
            this.cardLowStockValue.Size = new System.Drawing.Size(255, 30);
            this.cardLowStockValue.TabIndex = 1;
            this.cardLowStockValue.Text = "0";
            // 
            // pnlSales
            // 
            this.pnlSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSales.Controls.Add(this.chart1);
            this.pnlSales.Controls.Add(this.pnlSalesTitle);
            this.pnlSales.Controls.Add(this.cmbSalesPeriod);
            this.pnlSales.Location = new System.Drawing.Point(28, 189);
            this.pnlSales.Name = "pnlSales";
            this.pnlSales.Size = new System.Drawing.Size(780, 275);
            this.pnlSales.TabIndex = 7;
            // 
            // chart1
            // 
            chartArea3.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chart1.Legends.Add(legend3);
            this.chart1.Location = new System.Drawing.Point(18, 40);
            this.chart1.Name = "chart1";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chart1.Series.Add(series3);
            this.chart1.Size = new System.Drawing.Size(731, 207);
            this.chart1.TabIndex = 3;
            this.chart1.Text = "chart1";
            // 
            // pnlSalesTitle
            // 
            this.pnlSalesTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.pnlSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(44)))), ((int)(((byte)(36)))));
            this.pnlSalesTitle.Location = new System.Drawing.Point(14, 12);
            this.pnlSalesTitle.Name = "pnlSalesTitle";
            this.pnlSalesTitle.Size = new System.Drawing.Size(752, 25);
            this.pnlSalesTitle.TabIndex = 0;
            this.pnlSalesTitle.Text = "Sales overview";
            // 
            // cmbSalesPeriod
            // 
            this.cmbSalesPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSalesPeriod.Items.AddRange(new object[] {
            "Last 7 days",
            "Last 30 days",
            "This year"});
            this.cmbSalesPeriod.Location = new System.Drawing.Point(650, 12);
            this.cmbSalesPeriod.Name = "cmbSalesPeriod";
            this.cmbSalesPeriod.Size = new System.Drawing.Size(112, 28);
            this.cmbSalesPeriod.TabIndex = 2;
            // 
            // pnlCategory
            // 
            this.pnlCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCategory.Controls.Add(this.chart2);
            this.pnlCategory.Controls.Add(this.pnlCategoryTitle);
            this.pnlCategory.Controls.Add(this.pnlCategorySub);
            this.pnlCategory.Location = new System.Drawing.Point(822, 189);
            this.pnlCategory.Name = "pnlCategory";
            this.pnlCategory.Size = new System.Drawing.Size(402, 275);
            this.pnlCategory.TabIndex = 8;
            // 
            // chart2
            // 
            chartArea4.Name = "ChartArea1";
            this.chart2.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chart2.Legends.Add(legend4);
            this.chart2.Location = new System.Drawing.Point(33, 68);
            this.chart2.Name = "chart2";
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chart2.Series.Add(series4);
            this.chart2.Size = new System.Drawing.Size(325, 167);
            this.chart2.TabIndex = 2;
            this.chart2.Text = "chart2";
            // 
            // pnlCategoryTitle
            // 
            this.pnlCategoryTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.pnlCategoryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(44)))), ((int)(((byte)(36)))));
            this.pnlCategoryTitle.Location = new System.Drawing.Point(14, 12);
            this.pnlCategoryTitle.Name = "pnlCategoryTitle";
            this.pnlCategoryTitle.Size = new System.Drawing.Size(374, 25);
            this.pnlCategoryTitle.TabIndex = 0;
            this.pnlCategoryTitle.Text = "Sales by category";
            // 
            // pnlCategorySub
            // 
            this.pnlCategorySub.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.pnlCategorySub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(132)))), ((int)(((byte)(121)))));
            this.pnlCategorySub.Location = new System.Drawing.Point(16, 37);
            this.pnlCategorySub.Name = "pnlCategorySub";
            this.pnlCategorySub.Size = new System.Drawing.Size(374, 18);
            this.pnlCategorySub.TabIndex = 1;
            this.pnlCategorySub.Text = "Today\'s distribution";
            // 
            // pnlTopProducts
            // 
            this.pnlTopProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTopProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTopProducts.Controls.Add(this.dataGridViewtopsellingproduct);
            this.pnlTopProducts.Controls.Add(this.pnlTopProductsTitle);
            this.pnlTopProducts.Controls.Add(this.lblViewReport);
            this.pnlTopProducts.Location = new System.Drawing.Point(28, 476);
            this.pnlTopProducts.Name = "pnlTopProducts";
            this.pnlTopProducts.Size = new System.Drawing.Size(690, 220);
            this.pnlTopProducts.TabIndex = 9;
            // 
            // dataGridViewtopsellingproduct
            // 
            this.dataGridViewtopsellingproduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewtopsellingproduct.Location = new System.Drawing.Point(20, 41);
            this.dataGridViewtopsellingproduct.Name = "dataGridViewtopsellingproduct";
            this.dataGridViewtopsellingproduct.RowHeadersWidth = 51;
            this.dataGridViewtopsellingproduct.Size = new System.Drawing.Size(641, 156);
            this.dataGridViewtopsellingproduct.TabIndex = 3;
            // 
            // pnlTopProductsTitle
            // 
            this.pnlTopProductsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.pnlTopProductsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(44)))), ((int)(((byte)(36)))));
            this.pnlTopProductsTitle.Location = new System.Drawing.Point(14, 12);
            this.pnlTopProductsTitle.Name = "pnlTopProductsTitle";
            this.pnlTopProductsTitle.Size = new System.Drawing.Size(662, 25);
            this.pnlTopProductsTitle.TabIndex = 0;
            this.pnlTopProductsTitle.Text = "Top selling products";
            // 
            // lblViewReport
            // 
            this.lblViewReport.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblViewReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblViewReport.Location = new System.Drawing.Point(570, 15);
            this.lblViewReport.Name = "lblViewReport";
            this.lblViewReport.Size = new System.Drawing.Size(100, 20);
            this.lblViewReport.TabIndex = 2;
            this.lblViewReport.Text = "View report  →";
            // 
            // pnlLowStock
            // 
            this.pnlLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlLowStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLowStock.Controls.Add(this.dataGridViewlowstockalert);
            this.pnlLowStock.Controls.Add(this.pnlLowStockTitle);
            this.pnlLowStock.Controls.Add(this.lblViewInventory);
            this.pnlLowStock.Location = new System.Drawing.Point(732, 476);
            this.pnlLowStock.Name = "pnlLowStock";
            this.pnlLowStock.Size = new System.Drawing.Size(492, 220);
            this.pnlLowStock.TabIndex = 10;
            // 
            // dataGridViewlowstockalert
            // 
            this.dataGridViewlowstockalert.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewlowstockalert.Location = new System.Drawing.Point(18, 41);
            this.dataGridViewlowstockalert.Name = "dataGridViewlowstockalert";
            this.dataGridViewlowstockalert.RowHeadersWidth = 51;
            this.dataGridViewlowstockalert.Size = new System.Drawing.Size(451, 156);
            this.dataGridViewlowstockalert.TabIndex = 4;
            // 
            // pnlLowStockTitle
            // 
            this.pnlLowStockTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.pnlLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(44)))), ((int)(((byte)(36)))));
            this.pnlLowStockTitle.Location = new System.Drawing.Point(14, 12);
            this.pnlLowStockTitle.Name = "pnlLowStockTitle";
            this.pnlLowStockTitle.Size = new System.Drawing.Size(464, 25);
            this.pnlLowStockTitle.TabIndex = 0;
            this.pnlLowStockTitle.Text = "Low stock alert";
            // 
            // lblViewInventory
            // 
            this.lblViewInventory.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblViewInventory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblViewInventory.Location = new System.Drawing.Point(368, 15);
            this.lblViewInventory.Name = "lblViewInventory";
            this.lblViewInventory.Size = new System.Drawing.Size(115, 20);
            this.lblViewInventory.TabIndex = 2;
            this.lblViewInventory.Text = "View inventory  →";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1500, 780);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1180, 700);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Greenshelf - Dashboard";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebarFooter.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.cardRevenue.ResumeLayout(false);
            this.cardOrders.ResumeLayout(false);
            this.cardProducts.ResumeLayout(false);
            this.cardLowStock.ResumeLayout(false);
            this.pnlSales.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.pnlCategory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart2)).EndInit();
            this.pnlTopProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewtopsellingproduct)).EndInit();
            this.pnlLowStock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewlowstockalert)).EndInit();
            this.ResumeLayout(false);

        }

        private DataGridView dataGridViewtopsellingproduct;
        private DataGridView dataGridViewlowstockalert;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart2;
        private Label lblSales;
        private Label lblSuppliers;
    }
}

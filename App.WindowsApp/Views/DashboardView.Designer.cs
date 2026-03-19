using System.Windows.Forms;
    
namespace App.WindowsApp.Views
{
    partial class DashboardView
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
            tblDashboard = new TableLayoutPanel();
            panel2 = new Panel();
            listView1 = new ListView();
            cOrder = new ColumnHeader();
            cCustomer = new ColumnHeader();
            columnHeader1 = new ColumnHeader();
            lblRecentOrder = new Label();
            tblKpi = new TableLayoutPanel();
            pnlSales = new Panel();
            lblSalesV = new Label();
            lblSalesT = new Label();
            pnlOrders = new Panel();
            lblOrdersV = new Label();
            lblOrdersT = new Label();
            pnlRevenue = new Panel();
            lblRevenueV = new Label();
            lblRevenueT = new Label();
            panel1 = new Panel();
            lvLowStock = new ListView();
            productColumn = new ColumnHeader();
            stockColumn = new ColumnHeader();
            lblLowStock = new Label();
            tblDashboard.SuspendLayout();
            panel2.SuspendLayout();
            tblKpi.SuspendLayout();
            pnlSales.SuspendLayout();
            pnlOrders.SuspendLayout();
            pnlRevenue.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tblDashboard
            // 
            tblDashboard.ColumnCount = 1;
            tblDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 23F));
            tblDashboard.Controls.Add(panel2, 0, 2);
            tblDashboard.Controls.Add(tblKpi, 0, 0);
            tblDashboard.Controls.Add(panel1, 0, 1);
            tblDashboard.Dock = DockStyle.Fill;
            tblDashboard.Location = new Point(0, 0);
            tblDashboard.Margin = new Padding(4, 3, 4, 3);
            tblDashboard.Name = "tblDashboard";
            tblDashboard.Padding = new Padding(19, 18, 19, 18);
            tblDashboard.RowCount = 3;
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 138F));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblDashboard.Size = new Size(887, 560);
            tblDashboard.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(listView1);
            panel2.Controls.Add(lblRecentOrder);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(23, 352);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(841, 187);
            panel2.TabIndex = 2;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { cOrder, cCustomer, columnHeader1 });
            listView1.Dock = DockStyle.Bottom;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(0, 38);
            listView1.Margin = new Padding(4, 3, 4, 3);
            listView1.Name = "listView1";
            listView1.Size = new Size(841, 149);
            listView1.TabIndex = 1;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // cOrder
            // 
            cOrder.Text = "OrderId";
            // 
            // cCustomer
            // 
            cCustomer.Text = "Customer";
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Total";
            // 
            // lblRecentOrder
            // 
            lblRecentOrder.AutoSize = true;
            lblRecentOrder.Location = new Point(37, 16);
            lblRecentOrder.Margin = new Padding(4, 0, 4, 0);
            lblRecentOrder.Name = "lblRecentOrder";
            lblRecentOrder.Size = new Size(79, 15);
            lblRecentOrder.TabIndex = 0;
            lblRecentOrder.Text = "Recent  Order";
            // 
            // tblKpi
            // 
            tblKpi.ColumnCount = 3;
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tblKpi.Controls.Add(pnlSales, 0, 0);
            tblKpi.Controls.Add(pnlOrders, 1, 0);
            tblKpi.Controls.Add(pnlRevenue, 2, 0);
            tblKpi.Dock = DockStyle.Fill;
            tblKpi.Location = new Point(23, 21);
            tblKpi.Margin = new Padding(4, 3, 4, 3);
            tblKpi.Name = "tblKpi";
            tblKpi.RowCount = 1;
            tblKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblKpi.Size = new Size(841, 132);
            tblKpi.TabIndex = 0;
            // 
            // pnlSales
            // 
            pnlSales.BackColor = Color.White;
            pnlSales.Controls.Add(lblSalesV);
            pnlSales.Controls.Add(lblSalesT);
            pnlSales.Dock = DockStyle.Fill;
            pnlSales.Location = new Point(4, 3);
            pnlSales.Margin = new Padding(4, 3, 4, 3);
            pnlSales.Name = "pnlSales";
            pnlSales.Size = new Size(269, 126);
            pnlSales.TabIndex = 0;
            // 
            // lblSalesV
            // 
            lblSalesV.AutoSize = true;
            lblSalesV.Location = new Point(140, 21);
            lblSalesV.Margin = new Padding(4, 0, 4, 0);
            lblSalesV.Name = "lblSalesV";
            lblSalesV.Size = new Size(25, 15);
            lblSalesV.TabIndex = 1;
            lblSalesV.Text = "163";
            // 
            // lblSalesT
            // 
            lblSalesT.AutoSize = true;
            lblSalesT.Location = new Point(30, 21);
            lblSalesT.Margin = new Padding(4, 0, 4, 0);
            lblSalesT.Name = "lblSalesT";
            lblSalesT.Size = new Size(33, 15);
            lblSalesT.TabIndex = 0;
            lblSalesT.Text = "Sales";
            // 
            // pnlOrders
            // 
            pnlOrders.BackColor = Color.White;
            pnlOrders.Controls.Add(lblOrdersV);
            pnlOrders.Controls.Add(lblOrdersT);
            pnlOrders.Dock = DockStyle.Fill;
            pnlOrders.Location = new Point(281, 3);
            pnlOrders.Margin = new Padding(4, 3, 4, 3);
            pnlOrders.Name = "pnlOrders";
            pnlOrders.Size = new Size(269, 126);
            pnlOrders.TabIndex = 1;
            // 
            // lblOrdersV
            // 
            lblOrdersV.AutoSize = true;
            lblOrdersV.Location = new Point(184, 21);
            lblOrdersV.Margin = new Padding(4, 0, 4, 0);
            lblOrdersV.Name = "lblOrdersV";
            lblOrdersV.Size = new Size(19, 15);
            lblOrdersV.TabIndex = 1;
            lblOrdersV.Text = "33";
            // 
            // lblOrdersT
            // 
            lblOrdersT.AutoSize = true;
            lblOrdersT.Location = new Point(47, 21);
            lblOrdersT.Margin = new Padding(4, 0, 4, 0);
            lblOrdersT.Name = "lblOrdersT";
            lblOrdersT.Size = new Size(42, 15);
            lblOrdersT.TabIndex = 0;
            lblOrdersT.Text = "Orders";
            // 
            // pnlRevenue
            // 
            pnlRevenue.BackColor = Color.White;
            pnlRevenue.Controls.Add(lblRevenueV);
            pnlRevenue.Controls.Add(lblRevenueT);
            pnlRevenue.Dock = DockStyle.Fill;
            pnlRevenue.Location = new Point(558, 3);
            pnlRevenue.Margin = new Padding(4, 3, 4, 3);
            pnlRevenue.Name = "pnlRevenue";
            pnlRevenue.Size = new Size(279, 126);
            pnlRevenue.TabIndex = 2;
            pnlRevenue.Paint += pnlRevenue_Paint;
            // 
            // lblRevenueV
            // 
            lblRevenueV.AutoSize = true;
            lblRevenueV.Location = new Point(167, 35);
            lblRevenueV.Margin = new Padding(4, 0, 4, 0);
            lblRevenueV.Name = "lblRevenueV";
            lblRevenueV.Size = new Size(64, 15);
            lblRevenueV.TabIndex = 1;
            lblRevenueV.Text = "33,356 PKR";
            // 
            // lblRevenueT
            // 
            lblRevenueT.AutoSize = true;
            lblRevenueT.Location = new Point(51, 35);
            lblRevenueT.Margin = new Padding(4, 0, 4, 0);
            lblRevenueT.Name = "lblRevenueT";
            lblRevenueT.Size = new Size(52, 15);
            lblRevenueT.TabIndex = 0;
            lblRevenueT.Text = "Revenue";
            // 
            // panel1
            // 
            panel1.Controls.Add(lvLowStock);
            panel1.Controls.Add(lblLowStock);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(23, 159);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(841, 187);
            panel1.TabIndex = 1;
            // 
            // lvLowStock
            // 
            lvLowStock.Columns.AddRange(new ColumnHeader[] { productColumn, stockColumn });
            lvLowStock.Dock = DockStyle.Bottom;
            lvLowStock.FullRowSelect = true;
            lvLowStock.GridLines = true;
            lvLowStock.Location = new Point(0, 38);
            lvLowStock.Margin = new Padding(4, 3, 4, 3);
            lvLowStock.Name = "lvLowStock";
            lvLowStock.Size = new Size(841, 149);
            lvLowStock.TabIndex = 1;
            lvLowStock.UseCompatibleStateImageBehavior = false;
            lvLowStock.View = View.Details;
            // 
            // productColumn
            // 
            productColumn.Text = "Product";
            // 
            // stockColumn
            // 
            stockColumn.Text = "Stock";
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.Location = new Point(37, 16);
            lblLowStock.Margin = new Padding(4, 0, 4, 0);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(61, 15);
            lblLowStock.TabIndex = 0;
            lblLowStock.Text = "Low Stock";
            // 
            // DashboardView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tblDashboard);
            Margin = new Padding(4, 3, 4, 3);
            Name = "DashboardView";
            Size = new Size(887, 560);
            tblDashboard.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tblKpi.ResumeLayout(false);
            pnlSales.ResumeLayout(false);
            pnlSales.PerformLayout();
            pnlOrders.ResumeLayout(false);
            pnlOrders.PerformLayout();
            pnlRevenue.ResumeLayout(false);
            pnlRevenue.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblDashboard;
        private System.Windows.Forms.TableLayoutPanel tblKpi;
        private System.Windows.Forms.Panel pnlSales;
        private System.Windows.Forms.Panel pnlOrders;
        private System.Windows.Forms.Panel pnlRevenue;
        private System.Windows.Forms.Label lblSalesV;
        private System.Windows.Forms.Label lblSalesT;
        private System.Windows.Forms.Label lblOrdersV;
        private System.Windows.Forms.Label lblOrdersT;
        private System.Windows.Forms.Label lblRevenueV;
        private System.Windows.Forms.Label lblRevenueT;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListView lvLowStock;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.ColumnHeader productColumn;
        private System.Windows.Forms.ColumnHeader stockColumn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader cOrder;
        private System.Windows.Forms.ColumnHeader cCustomer;
        private System.Windows.Forms.Label lblRecentOrder;
        private System.Windows.Forms.ColumnHeader columnHeader1;
    }
}

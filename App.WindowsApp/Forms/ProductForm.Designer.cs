namespace App.WindowsApp.Forms
{
    partial class ProductForm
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
            panel1 = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            pnlproductdetails = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            pnlname = new Panel();
            lblname = new Label();
            pnlcategory = new Panel();
            lblcategory = new Label();
            pnlprice = new Panel();
            lblprice = new Label();
            pnlstocks = new Panel();
            lblstock = new Label();
            pnlstatus = new Panel();
            lblstatus = new Label();
            pnlID = new Panel();
            ID = new Label();
            txtName = new TextBox();
            cmbCategory = new ComboBox();
            nuPrice = new NumericUpDown();
            nuStock = new NumericUpDown();
            cmbStatus = new ComboBox();
            txtId = new TextBox();
            panel1.SuspendLayout();
            pnlproductdetails.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnlname.SuspendLayout();
            pnlcategory.SuspendLayout();
            pnlprice.SuspendLayout();
            pnlstocks.SuspendLayout();
            pnlstatus.SuspendLayout();
            pnlID.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nuPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nuStock).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnCancel);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 350);
            panel1.Name = "panel1";
            panel1.Size = new Size(718, 100);
            panel1.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.AutoSize = true;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Image = Properties.Resources.icons8_save_32;
            btnSave.Location = new Point(604, 37);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 38);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.AutoSize = true;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Image = Properties.Resources.icons8_cancel_32;
            btnCancel.Location = new Point(487, 37);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 38);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Cancel";
            btnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // pnlproductdetails
            // 
            pnlproductdetails.Controls.Add(tableLayoutPanel1);
            pnlproductdetails.Dock = DockStyle.Top;
            pnlproductdetails.Location = new Point(0, 0);
            pnlproductdetails.Name = "pnlproductdetails";
            pnlproductdetails.Size = new Size(718, 287);
            pnlproductdetails.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanel1.Controls.Add(pnlname, 0, 0);
            tableLayoutPanel1.Controls.Add(pnlcategory, 0, 1);
            tableLayoutPanel1.Controls.Add(pnlprice, 0, 2);
            tableLayoutPanel1.Controls.Add(pnlstocks, 0, 3);
            tableLayoutPanel1.Controls.Add(pnlstatus, 0, 4);
            tableLayoutPanel1.Controls.Add(pnlID, 0, 5);
            tableLayoutPanel1.Controls.Add(txtName, 1, 0);
            tableLayoutPanel1.Controls.Add(cmbCategory, 1, 1);
            tableLayoutPanel1.Controls.Add(nuPrice, 1, 2);
            tableLayoutPanel1.Controls.Add(nuStock, 1, 3);
            tableLayoutPanel1.Controls.Add(cmbStatus, 1, 4);
            tableLayoutPanel1.Controls.Add(txtId, 1, 5);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(718, 287);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // pnlname
            // 
            pnlname.Controls.Add(lblname);
            pnlname.Dock = DockStyle.Fill;
            pnlname.Location = new Point(3, 3);
            pnlname.Name = "pnlname";
            pnlname.Size = new Size(137, 41);
            pnlname.TabIndex = 1;
            pnlname.Paint += pnlname_Paint;
            // 
            // lblname
            // 
            lblname.Dock = DockStyle.Fill;
            lblname.Location = new Point(0, 0);
            lblname.Name = "lblname";
            lblname.Size = new Size(137, 41);
            lblname.TabIndex = 0;
            lblname.Text = "Name";
            lblname.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlcategory
            // 
            pnlcategory.Controls.Add(lblcategory);
            pnlcategory.Dock = DockStyle.Fill;
            pnlcategory.Location = new Point(3, 50);
            pnlcategory.Name = "pnlcategory";
            pnlcategory.Size = new Size(137, 41);
            pnlcategory.TabIndex = 2;
            // 
            // lblcategory
            // 
            lblcategory.Dock = DockStyle.Fill;
            lblcategory.Location = new Point(0, 0);
            lblcategory.Name = "lblcategory";
            lblcategory.Size = new Size(137, 41);
            lblcategory.TabIndex = 0;
            lblcategory.Text = "Category";
            lblcategory.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlprice
            // 
            pnlprice.Controls.Add(lblprice);
            pnlprice.Location = new Point(3, 97);
            pnlprice.Name = "pnlprice";
            pnlprice.Size = new Size(137, 41);
            pnlprice.TabIndex = 3;
            // 
            // lblprice
            // 
            lblprice.Dock = DockStyle.Fill;
            lblprice.Location = new Point(0, 0);
            lblprice.Name = "lblprice";
            lblprice.Size = new Size(137, 41);
            lblprice.TabIndex = 0;
            lblprice.Text = "Price";
            lblprice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlstocks
            // 
            pnlstocks.Controls.Add(lblstock);
            pnlstocks.Dock = DockStyle.Fill;
            pnlstocks.Location = new Point(3, 144);
            pnlstocks.Name = "pnlstocks";
            pnlstocks.Size = new Size(137, 41);
            pnlstocks.TabIndex = 4;
            // 
            // lblstock
            // 
            lblstock.Dock = DockStyle.Fill;
            lblstock.Location = new Point(0, 0);
            lblstock.Name = "lblstock";
            lblstock.Size = new Size(137, 41);
            lblstock.TabIndex = 0;
            lblstock.Text = "Stock";
            lblstock.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlstatus
            // 
            pnlstatus.Controls.Add(lblstatus);
            pnlstatus.Location = new Point(3, 191);
            pnlstatus.Name = "pnlstatus";
            pnlstatus.Size = new Size(137, 41);
            pnlstatus.TabIndex = 5;
            // 
            // lblstatus
            // 
            lblstatus.Dock = DockStyle.Fill;
            lblstatus.Location = new Point(0, 0);
            lblstatus.Name = "lblstatus";
            lblstatus.Size = new Size(137, 41);
            lblstatus.TabIndex = 0;
            lblstatus.Text = "Status";
            lblstatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlID
            // 
            pnlID.Controls.Add(ID);
            pnlID.Dock = DockStyle.Fill;
            pnlID.Location = new Point(3, 238);
            pnlID.Name = "pnlID";
            pnlID.Size = new Size(137, 46);
            pnlID.TabIndex = 6;
            // 
            // ID
            // 
            ID.Dock = DockStyle.Fill;
            ID.Location = new Point(0, 0);
            ID.Name = "ID";
            ID.Size = new Size(137, 46);
            ID.TabIndex = 0;
            ID.Text = "ID";
            ID.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtName
            // 
            txtName.Dock = DockStyle.Fill;
            txtName.Location = new Point(146, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(569, 23);
            txtName.TabIndex = 0;
            // 
            // cmbCategory
            // 
            cmbCategory.Dock = DockStyle.Fill;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(146, 50);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(569, 23);
            cmbCategory.TabIndex = 1;
            // 
            // nuPrice
            // 
            nuPrice.Dock = DockStyle.Fill;
            nuPrice.Location = new Point(146, 97);
            nuPrice.Name = "nuPrice";
            nuPrice.Size = new Size(569, 23);
            nuPrice.TabIndex = 2;
            // 
            // nuStock
            // 
            nuStock.Dock = DockStyle.Fill;
            nuStock.Location = new Point(146, 144);
            nuStock.Name = "nuStock";
            nuStock.Size = new Size(569, 23);
            nuStock.TabIndex = 3;
            // 
            // cmbStatus
            // 
            cmbStatus.Dock = DockStyle.Fill;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(146, 191);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(569, 23);
            cmbStatus.TabIndex = 4;
            // 
            // txtId
            // 
            txtId.BackColor = SystemColors.Control;
            txtId.Dock = DockStyle.Fill;
            txtId.Location = new Point(146, 238);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(569, 23);
            txtId.TabIndex = 5;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(718, 450);
            Controls.Add(pnlproductdetails);
            Controls.Add(panel1);
            Name = "ProductForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ProductForm";
            FormClosing += ProductForm_FormClosing;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlproductdetails.ResumeLayout(false);
            pnlproductdetails.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            pnlname.ResumeLayout(false);
            pnlcategory.ResumeLayout(false);
            pnlprice.ResumeLayout(false);
            pnlstocks.ResumeLayout(false);
            pnlstatus.ResumeLayout(false);
            pnlID.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nuPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nuStock).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel pnlproductdetails;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel pnlname;
        private Label lblname;
        private Panel pnlcategory;
        private Label lblcategory;
        private Panel pnlprice;
        private Label lblprice;
        private Panel pnlstocks;
        private Label lblstock;
        private Panel pnlstatus;
        private Label lblstatus;
        private Panel pnlID;
        private Label ID;
        private TextBox txtName;
        private ComboBox cmbCategory;
        private NumericUpDown nuPrice;
        private NumericUpDown nuStock;
        private ComboBox cmbStatus;
        private TextBox txtId;
        private Button btnSave;
        private Button btnCancel;
    }
}
namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnCustomers = new Button();
            btnProducts = new Button();
            dgvCategories = new DataGridView();
            lblId = new Label();
            lblCategoryName = new Label();
            lblDescription = new Label();
            CategoryId = new DataGridViewTextBoxColumn();
            CategoryName = new DataGridViewTextBoxColumn();
            Description = new DataGridViewTextBoxColumn();
            DataGridViewCellStyle descriptionCellStyle = new DataGridViewCellStyle();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(20, 43);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(90, 27);
            txtId.TabStop = false;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(126, 43);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(271, 27);
            txtCategoryName.TabIndex = 0;
            // 
            // txtDescription
            // 
            txtDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescription.Location = new Point(413, 43);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(487, 68);
            txtDescription.TabIndex = 1;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(20, 130);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Nhập tên danh mục";
            txtKeyword.Size = new Size(240, 27);
            txtKeyword.TabIndex = 2;
            // 
            // btnLoad
            // 
            btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoad.Location = new Point(482, 127);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(100, 33);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Location = new Point(588, 127);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 33);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdate.Location = new Point(694, 127);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 33);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Location = new Point(800, 127);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 33);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(268, 127);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 33);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Columns.AddRange(new DataGridViewColumn[] { CategoryId, CategoryName, Description });
            dgvCategories.Location = new Point(20, 178);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(880, 332);
            dgvCategories.TabIndex = 8;
            dgvCategories.CellClick += dgvCategories_CellClick;
            //
            // btnCustomers
            //
            btnCustomers.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCustomers.Location = new Point(707, 527);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(193, 34);
            btnCustomers.TabIndex = 9;
            btnCustomers.Text = "Quản lý khách hàng";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;
            btnProducts.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnProducts.Location = new Point(504, 527);
            btnProducts.Size = new Size(193, 34);
            btnProducts.Name = "btnProducts";
            btnProducts.Text = "Danh sách sản phẩm";
            btnProducts.TabIndex = 10;
            btnProducts.Click += btnProducts_Click;
            //
            // CategoryId
            //
            CategoryId.DataPropertyName = "CategoryId";
            CategoryId.FillWeight = 15F;
            CategoryId.HeaderText = "Mã";
            CategoryId.MinimumWidth = 60;
            CategoryId.Name = "CategoryId";
            CategoryId.ReadOnly = true;
            //
            // CategoryName
            //
            CategoryName.DataPropertyName = "CategoryName";
            CategoryName.FillWeight = 35F;
            CategoryName.HeaderText = "Tên danh mục";
            CategoryName.MinimumWidth = 200;
            CategoryName.Name = "CategoryName";
            CategoryName.ReadOnly = true;
            //
            // Description
            //
            descriptionCellStyle.WrapMode = DataGridViewTriState.True;
            Description.DataPropertyName = "Description";
            Description.DefaultCellStyle = descriptionCellStyle;
            Description.FillWeight = 50F;
            Description.HeaderText = "Mô tả";
            Description.MinimumWidth = 250;
            Description.Name = "Description";
            Description.ReadOnly = true;
            //
            // lblId
            //
            lblId.AutoSize = true;
            lblId.Location = new Point(20, 17);
            lblId.Name = "lblId";
            lblId.Text = "Mã";
            //
            // lblCategoryName
            //
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(126, 17);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Text = "Tên danh mục";
            //
            // lblDescription
            //
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(413, 17);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Mô tả";
            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 580);
            Controls.Add(btnCustomers);
            Controls.Add(btnProducts);
            Controls.Add(lblDescription);
            Controls.Add(lblCategoryName);
            Controls.Add(lblId);
            Controls.Add(dgvCategories);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(txtKeyword);
            Controls.Add(txtDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(txtId);
            MinimumSize = new Size(840, 440);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Snack & Drink 24h – Quản lý nhóm hàng";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnCustomers;
        private Button btnProducts;
        private DataGridView dgvCategories;
        private Label lblId;
        private Label lblCategoryName;
        private Label lblDescription;
        private DataGridViewTextBoxColumn CategoryId;
        private DataGridViewTextBoxColumn CategoryName;
        private DataGridViewTextBoxColumn Description;
    }
}

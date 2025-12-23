namespace OzonPickupPointApp
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.dataGridViewParcels = new System.Windows.Forms.DataGridView();
            this.textBoxOrderNumber = new System.Windows.Forms.TextBox();
            this.textBoxWeight = new System.Windows.Forms.TextBox();
            this.textBoxItemCount = new System.Windows.Forms.TextBox();
            this.textBoxAddress = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBoxCategory = new System.Windows.Forms.ComboBox();
            this.buttonAddParcel = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonLoad = new System.Windows.Forms.Button();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.buttonGroupByCategory = new System.Windows.Forms.Button();
            this.buttonSortPickupPoints = new System.Windows.Forms.Button();
            this.buttonFindByWeight = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewParcels)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewParcels
            // 
            this.dataGridViewParcels.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewParcels.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewParcels.Name = "dataGridViewParcels";
            this.dataGridViewParcels.Size = new System.Drawing.Size(240, 150);
            this.dataGridViewParcels.TabIndex = 0;
            // 
            // textBoxOrderNumber
            // 
            this.textBoxOrderNumber.Location = new System.Drawing.Point(274, 31);
            this.textBoxOrderNumber.Name = "textBoxOrderNumber";
            this.textBoxOrderNumber.Size = new System.Drawing.Size(152, 20);
            this.textBoxOrderNumber.TabIndex = 1;
            // 
            // textBoxWeight
            // 
            this.textBoxWeight.Location = new System.Drawing.Point(274, 88);
            this.textBoxWeight.Name = "textBoxWeight";
            this.textBoxWeight.Size = new System.Drawing.Size(152, 20);
            this.textBoxWeight.TabIndex = 2;
            // 
            // textBoxItemCount
            // 
            this.textBoxItemCount.Location = new System.Drawing.Point(271, 133);
            this.textBoxItemCount.Name = "textBoxItemCount";
            this.textBoxItemCount.Size = new System.Drawing.Size(152, 20);
            this.textBoxItemCount.TabIndex = 3;
            // 
            // textBoxAddress
            // 
            this.textBoxAddress.Location = new System.Drawing.Point(274, 189);
            this.textBoxAddress.Name = "textBoxAddress";
            this.textBoxAddress.Size = new System.Drawing.Size(152, 20);
            this.textBoxAddress.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(271, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Номер заказа";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(271, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Вес (кг)";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(271, 173);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Адрес ПВЗ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(268, 117);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Количество";
            // 
            // comboBoxCategory
            // 
            this.comboBoxCategory.BackColor = System.Drawing.Color.White;
            this.comboBoxCategory.FormattingEnabled = true;
            this.comboBoxCategory.Items.AddRange(new object[] {
            "Упаковка целая",
            "Поврежденная",
            "Испорченный товар"});
            this.comboBoxCategory.Location = new System.Drawing.Point(497, 30);
            this.comboBoxCategory.Name = "comboBoxCategory";
            this.comboBoxCategory.Size = new System.Drawing.Size(229, 21);
            this.comboBoxCategory.TabIndex = 9;
            this.comboBoxCategory.SelectedIndexChanged += new System.EventHandler(this.comboBoxCategory_SelectedIndexChanged);
            // 
            // buttonAddParcel
            // 
            this.buttonAddParcel.Location = new System.Drawing.Point(12, 390);
            this.buttonAddParcel.Name = "buttonAddParcel";
            this.buttonAddParcel.Size = new System.Drawing.Size(124, 48);
            this.buttonAddParcel.TabIndex = 10;
            this.buttonAddParcel.Text = "Добавить посылку";
            this.buttonAddParcel.UseVisualStyleBackColor = true;
            this.buttonAddParcel.Click += new System.EventHandler(this.buttonAddParcel_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(142, 390);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(124, 48);
            this.buttonSave.TabIndex = 11;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonLoad
            // 
            this.buttonLoad.Location = new System.Drawing.Point(274, 390);
            this.buttonLoad.Name = "buttonLoad";
            this.buttonLoad.Size = new System.Drawing.Size(124, 48);
            this.buttonLoad.TabIndex = 12;
            this.buttonLoad.Text = "Загрузить";
            this.buttonLoad.UseVisualStyleBackColor = true;
            this.buttonLoad.Click += new System.EventHandler(this.buttonLoad_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 25);
            this.toolStrip1.TabIndex = 13;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "toolStripButton1";
            // 
            // buttonGroupByCategory
            // 
            this.buttonGroupByCategory.Location = new System.Drawing.Point(274, 336);
            this.buttonGroupByCategory.Name = "buttonGroupByCategory";
            this.buttonGroupByCategory.Size = new System.Drawing.Size(124, 48);
            this.buttonGroupByCategory.TabIndex = 16;
            this.buttonGroupByCategory.Text = "Группировка по категориям";
            this.buttonGroupByCategory.UseVisualStyleBackColor = true;
            this.buttonGroupByCategory.Click += new System.EventHandler(this.buttonGroupByCategory_Click);
            // 
            // buttonSortPickupPoints
            // 
            this.buttonSortPickupPoints.Location = new System.Drawing.Point(142, 336);
            this.buttonSortPickupPoints.Name = "buttonSortPickupPoints";
            this.buttonSortPickupPoints.Size = new System.Drawing.Size(124, 48);
            this.buttonSortPickupPoints.TabIndex = 15;
            this.buttonSortPickupPoints.Text = "ПВЗ по количеству";
            this.buttonSortPickupPoints.UseVisualStyleBackColor = true;
            this.buttonSortPickupPoints.Click += new System.EventHandler(this.buttonSortPickupPoints_Click);
            // 
            // buttonFindByWeight
            // 
            this.buttonFindByWeight.Location = new System.Drawing.Point(12, 336);
            this.buttonFindByWeight.Name = "buttonFindByWeight";
            this.buttonFindByWeight.Size = new System.Drawing.Size(124, 48);
            this.buttonFindByWeight.TabIndex = 14;
            this.buttonFindByWeight.Text = "Поиск по весу";
            this.buttonFindByWeight.UseVisualStyleBackColor = true;
            this.buttonFindByWeight.Click += new System.EventHandler(this.buttonFindByWeight_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonGroupByCategory);
            this.Controls.Add(this.buttonSortPickupPoints);
            this.Controls.Add(this.buttonFindByWeight);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.buttonLoad);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonAddParcel);
            this.Controls.Add(this.comboBoxCategory);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxAddress);
            this.Controls.Add(this.textBoxItemCount);
            this.Controls.Add(this.textBoxWeight);
            this.Controls.Add(this.textBoxOrderNumber);
            this.Controls.Add(this.dataGridViewParcels);
            this.Name = "MainForm";
            this.Text = "Главная";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewParcels)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewParcels;
        private System.Windows.Forms.TextBox textBoxOrderNumber;
        private System.Windows.Forms.TextBox textBoxWeight;
        private System.Windows.Forms.TextBox textBoxItemCount;
        private System.Windows.Forms.TextBox textBoxAddress;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBoxCategory;
        private System.Windows.Forms.Button buttonAddParcel;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonLoad;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.Button buttonGroupByCategory;
        private System.Windows.Forms.Button buttonSortPickupPoints;
        private System.Windows.Forms.Button buttonFindByWeight;
    }
}


namespace SampleCrud
{
    partial class StudentCRUD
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentCRUD));
            this.ID = new System.Windows.Forms.Label();
            this.IDTB = new System.Windows.Forms.TextBox();
            this.NAMETB = new System.Windows.Forms.TextBox();
            this.NAME = new System.Windows.Forms.Label();
            this.AGETB = new System.Windows.Forms.TextBox();
            this.AGE = new System.Windows.Forms.Label();
            this.BTNINSERT = new System.Windows.Forms.Button();
            this.BTNUPDATE = new System.Windows.Forms.Button();
            this.BTNDELETE = new System.Windows.Forms.Button();
            this.BTNSEARCH = new System.Windows.Forms.Button();
            this.GRID1 = new System.Windows.Forms.DataGridView();
            this.BTNSHOWALL = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.sampleCrudDataSet = new SampleCrud.SampleCrudDataSet();
            this.studentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.studentsTableAdapter = new SampleCrud.SampleCrudDataSetTableAdapters.StudentsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.GRID1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sampleCrudDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.studentsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // ID
            // 
            this.ID.AutoSize = true;
            this.ID.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ID.Location = new System.Drawing.Point(124, 121);
            this.ID.Name = "ID";
            this.ID.Size = new System.Drawing.Size(38, 29);
            this.ID.TabIndex = 0;
            this.ID.Text = "ID";
            // 
            // IDTB
            // 
            this.IDTB.BackColor = System.Drawing.Color.PowderBlue;
            this.IDTB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.IDTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IDTB.Location = new System.Drawing.Point(162, 121);
            this.IDTB.Name = "IDTB";
            this.IDTB.Size = new System.Drawing.Size(228, 26);
            this.IDTB.TabIndex = 0;
            // 
            // NAMETB
            // 
            this.NAMETB.BackColor = System.Drawing.Color.PowderBlue;
            this.NAMETB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NAMETB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NAMETB.ForeColor = System.Drawing.Color.Black;
            this.NAMETB.Location = new System.Drawing.Point(162, 178);
            this.NAMETB.Name = "NAMETB";
            this.NAMETB.Size = new System.Drawing.Size(228, 26);
            this.NAMETB.TabIndex = 1;
            // 
            // NAME
            // 
            this.NAME.AutoSize = true;
            this.NAME.BackColor = System.Drawing.Color.DarkSlateGray;
            this.NAME.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NAME.Location = new System.Drawing.Point(76, 177);
            this.NAME.Name = "NAME";
            this.NAME.Size = new System.Drawing.Size(86, 29);
            this.NAME.TabIndex = 2;
            this.NAME.Text = "NAME";
            // 
            // AGETB
            // 
            this.AGETB.BackColor = System.Drawing.Color.PowderBlue;
            this.AGETB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.AGETB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AGETB.ForeColor = System.Drawing.Color.Black;
            this.AGETB.Location = new System.Drawing.Point(162, 231);
            this.AGETB.Name = "AGETB";
            this.AGETB.Size = new System.Drawing.Size(228, 26);
            this.AGETB.TabIndex = 2;
            // 
            // AGE
            // 
            this.AGE.AutoSize = true;
            this.AGE.BackColor = System.Drawing.Color.DarkSlateGray;
            this.AGE.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AGE.Location = new System.Drawing.Point(97, 230);
            this.AGE.Name = "AGE";
            this.AGE.Size = new System.Drawing.Size(65, 29);
            this.AGE.TabIndex = 4;
            this.AGE.Text = "AGE";
            // 
            // BTNINSERT
            // 
            this.BTNINSERT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.BTNINSERT.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNINSERT.Location = new System.Drawing.Point(39, 321);
            this.BTNINSERT.Name = "BTNINSERT";
            this.BTNINSERT.Size = new System.Drawing.Size(112, 45);
            this.BTNINSERT.TabIndex = 6;
            this.BTNINSERT.Text = "INSERT";
            this.BTNINSERT.UseVisualStyleBackColor = false;
            this.BTNINSERT.Click += new System.EventHandler(this.BTNINSERT_Click);
            // 
            // BTNUPDATE
            // 
            this.BTNUPDATE.BackColor = System.Drawing.Color.Gold;
            this.BTNUPDATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNUPDATE.ForeColor = System.Drawing.Color.Black;
            this.BTNUPDATE.Location = new System.Drawing.Point(183, 321);
            this.BTNUPDATE.Name = "BTNUPDATE";
            this.BTNUPDATE.Size = new System.Drawing.Size(112, 45);
            this.BTNUPDATE.TabIndex = 7;
            this.BTNUPDATE.Text = "UPDATE";
            this.BTNUPDATE.UseVisualStyleBackColor = false;
            this.BTNUPDATE.Click += new System.EventHandler(this.BTNUPDATE_Click);
            // 
            // BTNDELETE
            // 
            this.BTNDELETE.BackColor = System.Drawing.Color.Red;
            this.BTNDELETE.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNDELETE.Location = new System.Drawing.Point(322, 321);
            this.BTNDELETE.Name = "BTNDELETE";
            this.BTNDELETE.Size = new System.Drawing.Size(112, 45);
            this.BTNDELETE.TabIndex = 8;
            this.BTNDELETE.Text = "DELETE";
            this.BTNDELETE.UseVisualStyleBackColor = false;
            this.BTNDELETE.Click += new System.EventHandler(this.BTNDELETE_Click);
            // 
            // BTNSEARCH
            // 
            this.BTNSEARCH.BackColor = System.Drawing.Color.Teal;
            this.BTNSEARCH.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNSEARCH.Location = new System.Drawing.Point(109, 392);
            this.BTNSEARCH.Name = "BTNSEARCH";
            this.BTNSEARCH.Size = new System.Drawing.Size(112, 45);
            this.BTNSEARCH.TabIndex = 9;
            this.BTNSEARCH.Text = "SEARCH";
            this.BTNSEARCH.UseVisualStyleBackColor = false;
            this.BTNSEARCH.Click += new System.EventHandler(this.BTNSEARCH_Click);
            // 
            // GRID1
            // 
            this.GRID1.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.GRID1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.GRID1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GRID1.BackgroundColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.OliveDrab;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GRID1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.GRID1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GRID1.DefaultCellStyle = dataGridViewCellStyle3;
            this.GRID1.EnableHeadersVisualStyles = false;
            this.GRID1.GridColor = System.Drawing.Color.White;
            this.GRID1.Location = new System.Drawing.Point(478, 103);
            this.GRID1.Name = "GRID1";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.InfoText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GRID1.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            this.GRID1.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.GRID1.Size = new System.Drawing.Size(429, 319);
            this.GRID1.TabIndex = 10;
            this.GRID1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GRID1_CellContentClick);
            // 
            // BTNSHOWALL
            // 
            this.BTNSHOWALL.BackColor = System.Drawing.Color.BlueViolet;
            this.BTNSHOWALL.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNSHOWALL.Location = new System.Drawing.Point(252, 392);
            this.BTNSHOWALL.Name = "BTNSHOWALL";
            this.BTNSHOWALL.Size = new System.Drawing.Size(112, 45);
            this.BTNSHOWALL.TabIndex = 11;
            this.BTNSHOWALL.Text = "SHOW ALL";
            this.BTNSHOWALL.UseVisualStyleBackColor = false;
            this.BTNSHOWALL.Click += new System.EventHandler(this.BTNSHOWALL_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Teal;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(345, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(243, 37);
            this.label1.TabIndex = 12;
            this.label1.Text = "SIMPLE CRUD";
            // 
            // sampleCrudDataSet
            // 
            this.sampleCrudDataSet.DataSetName = "SampleCrudDataSet";
            this.sampleCrudDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // studentsBindingSource
            // 
            this.studentsBindingSource.DataMember = "Students";
            this.studentsBindingSource.DataSource = this.sampleCrudDataSet;
            // 
            // studentsTableAdapter
            // 
            this.studentsTableAdapter.ClearBeforeFill = true;
            // 
            // StudentCRUD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(946, 478);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BTNSHOWALL);
            this.Controls.Add(this.GRID1);
            this.Controls.Add(this.BTNSEARCH);
            this.Controls.Add(this.BTNDELETE);
            this.Controls.Add(this.BTNUPDATE);
            this.Controls.Add(this.BTNINSERT);
            this.Controls.Add(this.AGETB);
            this.Controls.Add(this.AGE);
            this.Controls.Add(this.NAMETB);
            this.Controls.Add(this.NAME);
            this.Controls.Add(this.IDTB);
            this.Controls.Add(this.ID);
            this.ForeColor = System.Drawing.Color.White;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "StudentCRUD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CRUD-ASSINGMENT";
            this.Load += new System.EventHandler(this.StudentCRUD_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GRID1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sampleCrudDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.studentsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ID;
        private System.Windows.Forms.TextBox IDTB;
        private System.Windows.Forms.TextBox NAMETB;
        private System.Windows.Forms.Label NAME;
        private System.Windows.Forms.TextBox AGETB;
        private System.Windows.Forms.Label AGE;
        private System.Windows.Forms.Button BTNINSERT;
        private System.Windows.Forms.Button BTNUPDATE;
        private System.Windows.Forms.Button BTNDELETE;
        private System.Windows.Forms.Button BTNSEARCH;
        private System.Windows.Forms.DataGridView GRID1;
        private System.Windows.Forms.Button BTNSHOWALL;
        private System.Windows.Forms.Label label1;
        private SampleCrudDataSet sampleCrudDataSet;
        private System.Windows.Forms.BindingSource studentsBindingSource;
        private SampleCrudDataSetTableAdapters.StudentsTableAdapter studentsTableAdapter;
    }
}
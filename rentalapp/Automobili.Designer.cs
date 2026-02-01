using System;
using System.Windows.Forms;

namespace rentalapp
{
    partial class Automobili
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Automobili));
            this.Alabel1 = new System.Windows.Forms.Label();
            this.Alabel2 = new System.Windows.Forms.Label();
            this.Alabel3 = new System.Windows.Forms.Label();
            this.Alabel4 = new System.Windows.Forms.Label();
            this.Alabel5 = new System.Windows.Forms.Label();
            this.Alabel6 = new System.Windows.Forms.Label();
            this.TbRegistracija = new System.Windows.Forms.TextBox();
            this.TbModel = new System.Windows.Forms.TextBox();
            this.TbMarka = new System.Windows.Forms.TextBox();
            this.TbGodina = new System.Windows.Forms.TextBox();
            this.TbCijena = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnPreuzmi = new System.Windows.Forms.Button();
            this.comboBoxFilter = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Alabel7 = new System.Windows.Forms.Label();
            this.buttonNazad = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.labelProgress = new System.Windows.Forms.Label();
            this.BtnSortByPrice = new System.Windows.Forms.Button();
            this.labelPorez = new System.Windows.Forms.Label();
            this.textBoxPorez = new System.Windows.Forms.TextBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.btnUpload = new System.Windows.Forms.Button();
            this.SlikaPictureBox = new System.Windows.Forms.PictureBox();
            this.btnProvjeriAutenticnost = new System.Windows.Forms.Button();
            this.TbPunaCijena = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SlikaPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // Alabel1
            // 
            resources.ApplyResources(this.Alabel1, "Alabel1");
            this.Alabel1.Name = "Alabel1";
            this.Alabel1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Alabel2
            // 
            resources.ApplyResources(this.Alabel2, "Alabel2");
            this.Alabel2.Name = "Alabel2";
            // 
            // Alabel3
            // 
            resources.ApplyResources(this.Alabel3, "Alabel3");
            this.Alabel3.Name = "Alabel3";
            // 
            // Alabel4
            // 
            resources.ApplyResources(this.Alabel4, "Alabel4");
            this.Alabel4.Name = "Alabel4";
            // 
            // Alabel5
            // 
            resources.ApplyResources(this.Alabel5, "Alabel5");
            this.Alabel5.Name = "Alabel5";
            // 
            // Alabel6
            // 
            resources.ApplyResources(this.Alabel6, "Alabel6");
            this.Alabel6.Name = "Alabel6";
            // 
            // TbRegistracija
            // 
            resources.ApplyResources(this.TbRegistracija, "TbRegistracija");
            this.TbRegistracija.Name = "TbRegistracija";
            this.TbRegistracija.TextChanged += new System.EventHandler(this.TbRegistracija_TextChanged);
            // 
            // TbModel
            // 
            resources.ApplyResources(this.TbModel, "TbModel");
            this.TbModel.Name = "TbModel";
            // 
            // TbMarka
            // 
            resources.ApplyResources(this.TbMarka, "TbMarka");
            this.TbMarka.Name = "TbMarka";
            // 
            // TbGodina
            // 
            resources.ApplyResources(this.TbGodina, "TbGodina");
            this.TbGodina.Name = "TbGodina";
            // 
            // TbCijena
            // 
            resources.ApplyResources(this.TbCijena, "TbCijena");
            this.TbCijena.Name = "TbCijena";
            this.TbCijena.TextChanged += new System.EventHandler(this.TbCijena_TextChanged);
            // 
            // comboBox1
            // 
            resources.ApplyResources(this.comboBox1, "comboBox1");
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Name = "comboBox1";
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            resources.ApplyResources(this.button2, "button2");
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            resources.ApplyResources(this.button3, "button3");
            this.button3.Name = "button3";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnPreuzmi
            // 
            resources.ApplyResources(this.btnPreuzmi, "btnPreuzmi");
            this.btnPreuzmi.Name = "btnPreuzmi";
            this.btnPreuzmi.Click += new System.EventHandler(this.btnPreuzmi_Click);
            // 
            // comboBoxFilter
            // 
            resources.ApplyResources(this.comboBoxFilter, "comboBoxFilter");
            this.comboBoxFilter.FormattingEnabled = true;
            this.comboBoxFilter.Name = "comboBoxFilter";
            this.comboBoxFilter.SelectedIndexChanged += new System.EventHandler(this.comboBoxFilter_SelectedIndexChanged);
            // 
            // dataGridView1
            // 
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Alabel7
            // 
            resources.ApplyResources(this.Alabel7, "Alabel7");
            this.Alabel7.Name = "Alabel7";
            this.Alabel7.Click += new System.EventHandler(this.label7_Click);
            // 
            // buttonNazad
            // 
            resources.ApplyResources(this.buttonNazad, "buttonNazad");
            this.buttonNazad.Name = "buttonNazad";
            this.buttonNazad.UseVisualStyleBackColor = true;
            this.buttonNazad.Click += new System.EventHandler(this.buttonNazad_Click);
            // 
            // progressBar
            // 
            resources.ApplyResources(this.progressBar, "progressBar");
            this.progressBar.Name = "progressBar";
            this.progressBar.Click += new System.EventHandler(this.progressBar_Click);
            // 
            // labelProgress
            // 
            resources.ApplyResources(this.labelProgress, "labelProgress");
            this.labelProgress.Name = "labelProgress";
            // 
            // BtnSortByPrice
            // 
            resources.ApplyResources(this.BtnSortByPrice, "BtnSortByPrice");
            this.BtnSortByPrice.Name = "BtnSortByPrice";
            this.BtnSortByPrice.UseVisualStyleBackColor = true;
            this.BtnSortByPrice.Click += new System.EventHandler(this.BtnSortByPrice_Click);
            // 
            // labelPorez
            // 
            resources.ApplyResources(this.labelPorez, "labelPorez");
            this.labelPorez.Name = "labelPorez";
            // 
            // textBoxPorez
            // 
            resources.ApplyResources(this.textBoxPorez, "textBoxPorez");
            this.textBoxPorez.Name = "textBoxPorez";
            this.textBoxPorez.TextChanged += new System.EventHandler(this.textBoxPorez_TextChanged);
            // 
            // comboBox2
            // 
            resources.ApplyResources(this.comboBox2, "comboBox2");
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            resources.GetString("comboBox2.Items"),
            resources.GetString("comboBox2.Items1"),
            resources.GetString("comboBox2.Items2")});
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // btnUpload
            // 
            resources.ApplyResources(this.btnUpload, "btnUpload");
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // SlikaPictureBox
            // 
            resources.ApplyResources(this.SlikaPictureBox, "SlikaPictureBox");
            this.SlikaPictureBox.Name = "SlikaPictureBox";
            this.SlikaPictureBox.TabStop = false;
            this.SlikaPictureBox.Click += new System.EventHandler(this.SlikaPictureBox_Click);
            // 
            // btnProvjeriAutenticnost
            // 
            resources.ApplyResources(this.btnProvjeriAutenticnost, "btnProvjeriAutenticnost");
            this.btnProvjeriAutenticnost.Name = "btnProvjeriAutenticnost";
            this.btnProvjeriAutenticnost.UseVisualStyleBackColor = true;
            this.btnProvjeriAutenticnost.Click += new System.EventHandler(this.btnProvjeriAutenticnost_Click);
            // 
            // TbPunaCijena
            // 
            resources.ApplyResources(this.TbPunaCijena, "TbPunaCijena");
            this.TbPunaCijena.Name = "TbPunaCijena";
            // 
            // Automobili
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.TbPunaCijena);
            this.Controls.Add(this.btnProvjeriAutenticnost);
            this.Controls.Add(this.btnUpload);
            this.Controls.Add(this.SlikaPictureBox);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.textBoxPorez);
            this.Controls.Add(this.labelPorez);
            this.Controls.Add(this.BtnSortByPrice);
            this.Controls.Add(this.labelProgress);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.buttonNazad);
            this.Controls.Add(this.Alabel7);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.comboBoxFilter);
            this.Controls.Add(this.btnPreuzmi);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.TbCijena);
            this.Controls.Add(this.TbGodina);
            this.Controls.Add(this.TbMarka);
            this.Controls.Add(this.TbModel);
            this.Controls.Add(this.TbRegistracija);
            this.Controls.Add(this.Alabel6);
            this.Controls.Add(this.Alabel5);
            this.Controls.Add(this.Alabel4);
            this.Controls.Add(this.Alabel3);
            this.Controls.Add(this.Alabel2);
            this.Controls.Add(this.Alabel1);
            this.Name = "Automobili";
            this.Load += new System.EventHandler(this.Automobili_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SlikaPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }



        private void label7_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void buttonGenerirajIzvjestaj_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Label Alabel1;
        private System.Windows.Forms.Label Alabel2;
        private System.Windows.Forms.Label Alabel3;
        private System.Windows.Forms.Label Alabel4;
        private System.Windows.Forms.Label Alabel5;
        private System.Windows.Forms.Label Alabel6;
        private System.Windows.Forms.TextBox TbRegistracija;
        private System.Windows.Forms.TextBox TbModel;
        private System.Windows.Forms.TextBox TbMarka;
        private System.Windows.Forms.TextBox TbGodina;
        private System.Windows.Forms.TextBox TbCijena;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnPreuzmi;
        private System.Windows.Forms.ComboBox comboBoxFilter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label Alabel7;
        private System.Windows.Forms.Button buttonNazad;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label labelProgress;
        private System.Windows.Forms.Button BtnSortByPrice;
        private System.Windows.Forms.Label labelPorez;
        private System.Windows.Forms.TextBox textBoxPorez;
        private System.Windows.Forms.ComboBox comboBox2;
        private Button btnUpload;
        private PictureBox SlikaPictureBox;
        private Button btnProvjeriAutenticnost;
        private TextBox TbPunaCijena;
    }
}
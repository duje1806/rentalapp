namespace rentalapp
{
    partial class Dijelovi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dijelovi));
            this.textBoxNaziv = new System.Windows.Forms.TextBox();
            this.textBoxKolicina = new System.Windows.Forms.TextBox();
            this.textBoxCijena = new System.Windows.Forms.TextBox();
            this.buttonDodaj = new System.Windows.Forms.Button();
            this.buttonUredi = new System.Windows.Forms.Button();
            this.buttonIzbrisi = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridViewDijelovi = new System.Windows.Forms.DataGridView();
            this.buttonIzracunaj = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDijelovi)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxNaziv
            // 
            resources.ApplyResources(this.textBoxNaziv, "textBoxNaziv");
            this.textBoxNaziv.Name = "textBoxNaziv";
            // 
            // textBoxKolicina
            // 
            resources.ApplyResources(this.textBoxKolicina, "textBoxKolicina");
            this.textBoxKolicina.Name = "textBoxKolicina";
            // 
            // textBoxCijena
            // 
            resources.ApplyResources(this.textBoxCijena, "textBoxCijena");
            this.textBoxCijena.Name = "textBoxCijena";
            // 
            // buttonDodaj
            // 
            resources.ApplyResources(this.buttonDodaj, "buttonDodaj");
            this.buttonDodaj.Name = "buttonDodaj";
            this.buttonDodaj.UseVisualStyleBackColor = true;
            this.buttonDodaj.Click += new System.EventHandler(this.buttonDodaj_Click);
            // 
            // buttonUredi
            // 
            resources.ApplyResources(this.buttonUredi, "buttonUredi");
            this.buttonUredi.Name = "buttonUredi";
            this.buttonUredi.UseVisualStyleBackColor = true;
            this.buttonUredi.Click += new System.EventHandler(this.buttonUredi_Click);
            // 
            // buttonIzbrisi
            // 
            resources.ApplyResources(this.buttonIzbrisi, "buttonIzbrisi");
            this.buttonIzbrisi.Name = "buttonIzbrisi";
            this.buttonIzbrisi.UseVisualStyleBackColor = true;
            this.buttonIzbrisi.Click += new System.EventHandler(this.buttonIzbrisi_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // dataGridViewDijelovi
            // 
            this.dataGridViewDijelovi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(this.dataGridViewDijelovi, "dataGridViewDijelovi");
            this.dataGridViewDijelovi.Name = "dataGridViewDijelovi";
            // 
            // buttonIzracunaj
            // 
            resources.ApplyResources(this.buttonIzracunaj, "buttonIzracunaj");
            this.buttonIzracunaj.Name = "buttonIzracunaj";
            this.buttonIzracunaj.UseVisualStyleBackColor = true;
            this.buttonIzracunaj.Click += new System.EventHandler(this.buttonIzracunaj_Click);
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Dijelovi
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.buttonIzracunaj);
            this.Controls.Add(this.dataGridViewDijelovi);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonIzbrisi);
            this.Controls.Add(this.buttonUredi);
            this.Controls.Add(this.buttonDodaj);
            this.Controls.Add(this.textBoxCijena);
            this.Controls.Add(this.textBoxKolicina);
            this.Controls.Add(this.textBoxNaziv);
            this.Name = "Dijelovi";
            this.Load += new System.EventHandler(this.Dijelovi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDijelovi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxNaziv;
        private System.Windows.Forms.TextBox textBoxKolicina;
        private System.Windows.Forms.TextBox textBoxCijena;
        private System.Windows.Forms.Button buttonDodaj;
        private System.Windows.Forms.Button buttonUredi;
        private System.Windows.Forms.Button buttonIzbrisi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dataGridViewDijelovi;
        private System.Windows.Forms.Button buttonIzracunaj;
        private System.Windows.Forms.Button button1;
    }
}
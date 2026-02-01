namespace rentalapp
{
    partial class PoslovniceForma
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PoslovniceForma));
            this.textBoxNaziv = new System.Windows.Forms.TextBox();
            this.textBoxAdresa = new System.Windows.Forms.TextBox();
            this.dataGridViewPoslovnice = new System.Windows.Forms.DataGridView();
            this.buttonDodajPoslovnicu = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.buttonUredi = new System.Windows.Forms.Button();
            this.buttonIzbrisi = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPoslovnice)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxNaziv
            // 
            resources.ApplyResources(this.textBoxNaziv, "textBoxNaziv");
            this.textBoxNaziv.Name = "textBoxNaziv";
            // 
            // textBoxAdresa
            // 
            resources.ApplyResources(this.textBoxAdresa, "textBoxAdresa");
            this.textBoxAdresa.Name = "textBoxAdresa";
            // 
            // dataGridViewPoslovnice
            // 
            resources.ApplyResources(this.dataGridViewPoslovnice, "dataGridViewPoslovnice");
            this.dataGridViewPoslovnice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPoslovnice.Name = "dataGridViewPoslovnice";
            // 
            // buttonDodajPoslovnicu
            // 
            resources.ApplyResources(this.buttonDodajPoslovnicu, "buttonDodajPoslovnicu");
            this.buttonDodajPoslovnicu.Name = "buttonDodajPoslovnicu";
            this.buttonDodajPoslovnicu.UseVisualStyleBackColor = true;
            this.buttonDodajPoslovnicu.Click += new System.EventHandler(this.buttonDodajPoslovnicu_Click_1);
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
            // statusStrip1
            // 
            resources.ApplyResources(this.statusStrip1, "statusStrip1");
            this.statusStrip1.Name = "statusStrip1";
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
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // PoslovniceForma
            // 
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.button1);
            this.Controls.Add(this.buttonIzbrisi);
            this.Controls.Add(this.buttonUredi);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonDodajPoslovnicu);
            this.Controls.Add(this.dataGridViewPoslovnice);
            this.Controls.Add(this.textBoxAdresa);
            this.Controls.Add(this.textBoxNaziv);
            this.Name = "PoslovniceForma";
            this.Load += new System.EventHandler(this.PoslovniceForma_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPoslovnice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textBoxNaziv;
        private System.Windows.Forms.TextBox textBoxAdresa;
        private System.Windows.Forms.DataGridView dataGridViewPoslovnice;
        private System.Windows.Forms.Button buttonDodajPoslovnicu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.Button buttonUredi;
        private System.Windows.Forms.Button buttonIzbrisi;
        private System.Windows.Forms.Button button1;
    }
}
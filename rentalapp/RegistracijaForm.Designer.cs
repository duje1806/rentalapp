namespace rentalapp
{
    partial class RegistracijaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistracijaForm));
            this.textPassword = new System.Windows.Forms.TextBox();
            this.textUsername = new System.Windows.Forms.TextBox();
            this.Password = new System.Windows.Forms.Label();
            this.Username = new System.Windows.Forms.Label();
            this.btnRegistrirajSe = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.labelPasswordStrength = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textPassword
            // 
            resources.ApplyResources(this.textPassword, "textPassword");
            this.textPassword.Name = "textPassword";
            this.toolTip1.SetToolTip(this.textPassword, resources.GetString("textPassword.ToolTip"));
            this.textPassword.TextChanged += new System.EventHandler(this.textPassword_TextChanged);
            // 
            // textUsername
            // 
            resources.ApplyResources(this.textUsername, "textUsername");
            this.textUsername.Name = "textUsername";
            this.toolTip1.SetToolTip(this.textUsername, resources.GetString("textUsername.ToolTip"));
            // 
            // Password
            // 
            resources.ApplyResources(this.Password, "Password");
            this.Password.Name = "Password";
            this.toolTip1.SetToolTip(this.Password, resources.GetString("Password.ToolTip"));
            // 
            // Username
            // 
            resources.ApplyResources(this.Username, "Username");
            this.Username.Name = "Username";
            this.toolTip1.SetToolTip(this.Username, resources.GetString("Username.ToolTip"));
            // 
            // btnRegistrirajSe
            // 
            resources.ApplyResources(this.btnRegistrirajSe, "btnRegistrirajSe");
            this.btnRegistrirajSe.Name = "btnRegistrirajSe";
            this.toolTip1.SetToolTip(this.btnRegistrirajSe, resources.GetString("btnRegistrirajSe.ToolTip"));
            this.btnRegistrirajSe.UseVisualStyleBackColor = true;
            this.btnRegistrirajSe.Click += new System.EventHandler(this.btnRegistrirajSe_Click);
            // 
            // toolTip1
            // 
            this.toolTip1.Popup += new System.Windows.Forms.PopupEventHandler(this.toolTip1_Popup_1);
            // 
            // labelPasswordStrength
            // 
            resources.ApplyResources(this.labelPasswordStrength, "labelPasswordStrength");
            this.labelPasswordStrength.Name = "labelPasswordStrength";
            this.toolTip1.SetToolTip(this.labelPasswordStrength, resources.GetString("labelPasswordStrength.ToolTip"));
            this.labelPasswordStrength.Click += new System.EventHandler(this.labelPasswordStrength_Click_1);
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.toolTip1.SetToolTip(this.button1, resources.GetString("button1.ToolTip"));
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // RegistracijaForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.labelPasswordStrength);
            this.Controls.Add(this.btnRegistrirajSe);
            this.Controls.Add(this.textPassword);
            this.Controls.Add(this.textUsername);
            this.Controls.Add(this.Password);
            this.Controls.Add(this.Username);
            this.Name = "RegistracijaForm";
            this.toolTip1.SetToolTip(this, resources.GetString("$this.ToolTip"));
            this.Load += new System.EventHandler(this.RegistracijaForm_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textPassword;
        private System.Windows.Forms.TextBox textUsername;
        private System.Windows.Forms.Label Password;
        private System.Windows.Forms.Label Username;
        private System.Windows.Forms.Button btnRegistrirajSe;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label labelPasswordStrength;
        private System.Windows.Forms.Button button1;
    }
}
namespace habilitations2024
{
    partial class FrmHabilitations
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbdev = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnPwd = new System.Windows.Forms.Button();
            this.gbAddDev = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tbNom = new System.Windows.Forms.TextBox();
            this.tbPrenom = new System.Windows.Forms.TextBox();
            this.tbMail = new System.Windows.Forms.TextBox();
            this.tbTel = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cbProfil = new System.Windows.Forms.ComboBox();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tbNewpwd = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbEncorePwd = new System.Windows.Forms.TextBox();
            this.btnAnnulerPwd = new System.Windows.Forms.Button();
            this.btnEnregistrerPwd = new System.Windows.Forms.Button();
            this.gbdev.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.gbAddDev.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbdev
            // 
            this.gbdev.Controls.Add(this.btnPwd);
            this.gbdev.Controls.Add(this.btnSupprimer);
            this.gbdev.Controls.Add(this.btnModifier);
            this.gbdev.Controls.Add(this.dataGridView1);
            this.gbdev.Location = new System.Drawing.Point(12, 12);
            this.gbdev.Name = "gbdev";
            this.gbdev.Size = new System.Drawing.Size(762, 188);
            this.gbdev.TabIndex = 0;
            this.gbdev.TabStop = false;
            this.gbdev.Text = "les développeurs";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 21);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(740, 130);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnModifier
            // 
            this.btnModifier.Location = new System.Drawing.Point(6, 157);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(77, 22);
            this.btnModifier.TabIndex = 1;
            this.btnModifier.Text = "modifier";
            this.btnModifier.UseVisualStyleBackColor = true;
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Location = new System.Drawing.Point(89, 157);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(77, 22);
            this.btnSupprimer.TabIndex = 2;
            this.btnSupprimer.Text = "supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            // 
            // btnPwd
            // 
            this.btnPwd.Location = new System.Drawing.Point(172, 157);
            this.btnPwd.Name = "btnPwd";
            this.btnPwd.Size = new System.Drawing.Size(77, 22);
            this.btnPwd.TabIndex = 3;
            this.btnPwd.Text = "changer pwd";
            this.btnPwd.UseVisualStyleBackColor = true;
            // 
            // gbAddDev
            // 
            this.gbAddDev.Controls.Add(this.btnAnnuler);
            this.gbAddDev.Controls.Add(this.btnEnregistrer);
            this.gbAddDev.Controls.Add(this.cbProfil);
            this.gbAddDev.Controls.Add(this.label5);
            this.gbAddDev.Controls.Add(this.tbTel);
            this.gbAddDev.Controls.Add(this.tbMail);
            this.gbAddDev.Controls.Add(this.tbPrenom);
            this.gbAddDev.Controls.Add(this.tbNom);
            this.gbAddDev.Controls.Add(this.label4);
            this.gbAddDev.Controls.Add(this.label3);
            this.gbAddDev.Controls.Add(this.label2);
            this.gbAddDev.Controls.Add(this.label1);
            this.gbAddDev.Location = new System.Drawing.Point(12, 216);
            this.gbAddDev.Name = "gbAddDev";
            this.gbAddDev.Size = new System.Drawing.Size(762, 169);
            this.gbAddDev.TabIndex = 1;
            this.gbAddDev.TabStop = false;
            this.gbAddDev.Text = "ajouter un développeur";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "nom";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "prenom";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(359, 31);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "mail";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(359, 64);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(21, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "tel";
            // 
            // tbNom
            // 
            this.tbNom.Location = new System.Drawing.Point(67, 28);
            this.tbNom.Name = "tbNom";
            this.tbNom.Size = new System.Drawing.Size(271, 22);
            this.tbNom.TabIndex = 4;
            // 
            // tbPrenom
            // 
            this.tbPrenom.Location = new System.Drawing.Point(67, 61);
            this.tbPrenom.Name = "tbPrenom";
            this.tbPrenom.Size = new System.Drawing.Size(271, 22);
            this.tbPrenom.TabIndex = 5;
            // 
            // tbMail
            // 
            this.tbMail.Location = new System.Drawing.Point(409, 28);
            this.tbMail.Name = "tbMail";
            this.tbMail.Size = new System.Drawing.Size(271, 22);
            this.tbMail.TabIndex = 6;
            // 
            // tbTel
            // 
            this.tbTel.Location = new System.Drawing.Point(409, 61);
            this.tbTel.Name = "tbTel";
            this.tbTel.Size = new System.Drawing.Size(142, 22);
            this.tbTel.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(359, 99);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "profil";
            // 
            // cbProfil
            // 
            this.cbProfil.FormattingEnabled = true;
            this.cbProfil.Location = new System.Drawing.Point(414, 97);
            this.cbProfil.Name = "cbProfil";
            this.cbProfil.Size = new System.Drawing.Size(137, 24);
            this.cbProfil.TabIndex = 9;
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Location = new System.Drawing.Point(9, 138);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(86, 25);
            this.btnEnregistrer.TabIndex = 10;
            this.btnEnregistrer.Text = "enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new System.Drawing.Point(101, 138);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(86, 25);
            this.btnAnnuler.TabIndex = 11;
            this.btnAnnuler.Text = "annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnAnnulerPwd);
            this.groupBox1.Controls.Add(this.tbEncorePwd);
            this.groupBox1.Controls.Add(this.btnEnregistrerPwd);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.tbNewpwd);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Location = new System.Drawing.Point(12, 400);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(762, 99);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "changer le mot de passe";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 36);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(32, 16);
            this.label6.TabIndex = 12;
            this.label6.Text = "pwd";
            // 
            // tbNewpwd
            // 
            this.tbNewpwd.Location = new System.Drawing.Point(65, 33);
            this.tbNewpwd.Name = "tbNewpwd";
            this.tbNewpwd.Size = new System.Drawing.Size(271, 22);
            this.tbNewpwd.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(359, 36);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(49, 16);
            this.label7.TabIndex = 12;
            this.label7.Text = "encore";
            // 
            // tbEncorePwd
            // 
            this.tbEncorePwd.Location = new System.Drawing.Point(414, 33);
            this.tbEncorePwd.Name = "tbEncorePwd";
            this.tbEncorePwd.Size = new System.Drawing.Size(271, 22);
            this.tbEncorePwd.TabIndex = 12;
            // 
            // btnAnnulerPwd
            // 
            this.btnAnnulerPwd.Location = new System.Drawing.Point(101, 68);
            this.btnAnnulerPwd.Name = "btnAnnulerPwd";
            this.btnAnnulerPwd.Size = new System.Drawing.Size(86, 25);
            this.btnAnnulerPwd.TabIndex = 13;
            this.btnAnnulerPwd.Text = "annuler";
            this.btnAnnulerPwd.UseVisualStyleBackColor = true;
            // 
            // btnEnregistrerPwd
            // 
            this.btnEnregistrerPwd.Location = new System.Drawing.Point(9, 68);
            this.btnEnregistrerPwd.Name = "btnEnregistrerPwd";
            this.btnEnregistrerPwd.Size = new System.Drawing.Size(86, 25);
            this.btnEnregistrerPwd.TabIndex = 12;
            this.btnEnregistrerPwd.Text = "enregistrer";
            this.btnEnregistrerPwd.UseVisualStyleBackColor = true;
            // 
            // FrmHabilitations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 523);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbAddDev);
            this.Controls.Add(this.gbdev);
            this.Name = "FrmHabilitations";
            this.Text = "FrmHabilitations";
            this.gbdev.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.gbAddDev.ResumeLayout(false);
            this.gbAddDev.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbdev;
        private System.Windows.Forms.Button btnPwd;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox gbAddDev;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.ComboBox cbProfil;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbTel;
        private System.Windows.Forms.TextBox tbMail;
        private System.Windows.Forms.TextBox tbPrenom;
        private System.Windows.Forms.TextBox tbNom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tbEncorePwd;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbNewpwd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnAnnulerPwd;
        private System.Windows.Forms.Button btnEnregistrerPwd;
    }
}


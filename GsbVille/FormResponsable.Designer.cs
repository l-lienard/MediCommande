namespace Mission1AP3
{
    partial class FormResponsable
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
            System.Windows.Forms.DataGridViewCellStyle styleCellules = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleDroite = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleDate = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblUtilisateur = new System.Windows.Forms.Label();
            this.lblFiltre = new System.Windows.Forms.Label();
            this.cbFiltre = new System.Windows.Forms.ComboBox();
            this.btnActualiser = new System.Windows.Forms.Button();
            this.dgvCommandes = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPraticien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMedicament = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            this.btnRefuser = new System.Windows.Forms.Button();
            this.btnAccepter = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandes)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitre
            //
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(95)))), ((int)(((byte)(158)))));
            this.lblTitre.Location = new System.Drawing.Point(18, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(199, 21);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Commandes des praticiens";
            //
            // lblUtilisateur
            //
            this.lblUtilisateur.ForeColor = System.Drawing.Color.DimGray;
            this.lblUtilisateur.Location = new System.Drawing.Point(620, 18);
            this.lblUtilisateur.Name = "lblUtilisateur";
            this.lblUtilisateur.Size = new System.Drawing.Size(220, 18);
            this.lblUtilisateur.TabIndex = 1;
            this.lblUtilisateur.Text = "Connecté :";
            this.lblUtilisateur.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblFiltre
            //
            this.lblFiltre.AutoSize = true;
            this.lblFiltre.Location = new System.Drawing.Point(20, 58);
            this.lblFiltre.Name = "lblFiltre";
            this.lblFiltre.Size = new System.Drawing.Size(55, 15);
            this.lblFiltre.TabIndex = 2;
            this.lblFiltre.Text = "Afficher :";
            //
            // cbFiltre
            //
            this.cbFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFiltre.FormattingEnabled = true;
            this.cbFiltre.Items.AddRange(new object[] {
            "Toutes",
            "En cours",
            "Terminées"});
            this.cbFiltre.Location = new System.Drawing.Point(82, 55);
            this.cbFiltre.Name = "cbFiltre";
            this.cbFiltre.Size = new System.Drawing.Size(150, 23);
            this.cbFiltre.TabIndex = 3;
            this.cbFiltre.SelectedIndexChanged += new System.EventHandler(this.cbFiltre_SelectedIndexChanged);
            //
            // btnActualiser
            //
            this.btnActualiser.Location = new System.Drawing.Point(242, 54);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Size = new System.Drawing.Size(100, 25);
            this.btnActualiser.TabIndex = 4;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = true;
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            //
            // dgvCommandes
            //
            this.dgvCommandes.AllowUserToAddRows = false;
            this.dgvCommandes.AllowUserToDeleteRows = false;
            this.dgvCommandes.AllowUserToResizeRows = false;
            this.dgvCommandes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCommandes.BackgroundColor = System.Drawing.Color.White;
            this.dgvCommandes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCommandes.ColumnHeadersHeight = 28;
            this.dgvCommandes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCommandes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colPraticien,
            this.colMedicament,
            this.colQuantite,
            this.colDate,
            this.colStatut});
            styleCellules.BackColor = System.Drawing.Color.White;
            styleCellules.Font = new System.Drawing.Font("Segoe UI", 9F);
            styleCellules.ForeColor = System.Drawing.Color.Black;
            styleCellules.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(229)))), ((int)(((byte)(245)))));
            styleCellules.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvCommandes.DefaultCellStyle = styleCellules;
            this.dgvCommandes.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvCommandes.Location = new System.Drawing.Point(20, 92);
            this.dgvCommandes.MultiSelect = false;
            this.dgvCommandes.Name = "dgvCommandes";
            this.dgvCommandes.ReadOnly = true;
            this.dgvCommandes.RowHeadersVisible = false;
            this.dgvCommandes.RowTemplate.Height = 26;
            this.dgvCommandes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCommandes.Size = new System.Drawing.Size(820, 360);
            this.dgvCommandes.TabIndex = 5;
            this.dgvCommandes.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCommandes_CellFormatting);
            this.dgvCommandes.SelectionChanged += new System.EventHandler(this.dgvCommandes_SelectionChanged);
            //
            // colId
            //
            this.colId.DataPropertyName = "Id";
            this.colId.FillWeight = 8F;
            this.colId.HeaderText = "N°";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            //
            // colPraticien
            //
            this.colPraticien.DataPropertyName = "Praticien";
            this.colPraticien.FillWeight = 18F;
            this.colPraticien.HeaderText = "Praticien";
            this.colPraticien.Name = "colPraticien";
            this.colPraticien.ReadOnly = true;
            //
            // colMedicament
            //
            this.colMedicament.DataPropertyName = "Medicament";
            this.colMedicament.FillWeight = 30F;
            this.colMedicament.HeaderText = "Médicament";
            this.colMedicament.Name = "colMedicament";
            this.colMedicament.ReadOnly = true;
            //
            // colQuantite
            //
            this.colQuantite.DataPropertyName = "Quantite";
            styleDroite.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colQuantite.DefaultCellStyle = styleDroite;
            this.colQuantite.FillWeight = 10F;
            this.colQuantite.HeaderText = "Quantité";
            this.colQuantite.Name = "colQuantite";
            this.colQuantite.ReadOnly = true;
            //
            // colDate
            //
            this.colDate.DataPropertyName = "DateCommande";
            styleDate.Format = "dd/MM/yyyy HH:mm";
            this.colDate.DefaultCellStyle = styleDate;
            this.colDate.FillWeight = 19F;
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            //
            // colStatut
            //
            this.colStatut.DataPropertyName = "Statut";
            this.colStatut.FillWeight = 15F;
            this.colStatut.HeaderText = "Statut";
            this.colStatut.Name = "colStatut";
            this.colStatut.ReadOnly = true;
            //
            // btnDeconnexion
            //
            this.btnDeconnexion.Location = new System.Drawing.Point(20, 467);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(110, 32);
            this.btnDeconnexion.TabIndex = 8;
            this.btnDeconnexion.Text = "Déconnexion";
            this.btnDeconnexion.UseVisualStyleBackColor = true;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);
            //
            // btnRefuser
            //
            this.btnRefuser.Location = new System.Drawing.Point(580, 467);
            this.btnRefuser.Name = "btnRefuser";
            this.btnRefuser.Size = new System.Drawing.Size(120, 32);
            this.btnRefuser.TabIndex = 7;
            this.btnRefuser.Text = "Refuser";
            this.btnRefuser.UseVisualStyleBackColor = true;
            this.btnRefuser.Click += new System.EventHandler(this.btnRefuser_Click);
            //
            // btnAccepter
            //
            this.btnAccepter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(95)))), ((int)(((byte)(158)))));
            this.btnAccepter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccepter.FlatAppearance.BorderSize = 0;
            this.btnAccepter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccepter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAccepter.ForeColor = System.Drawing.Color.White;
            this.btnAccepter.Location = new System.Drawing.Point(710, 467);
            this.btnAccepter.Name = "btnAccepter";
            this.btnAccepter.Size = new System.Drawing.Size(130, 32);
            this.btnAccepter.TabIndex = 6;
            this.btnAccepter.Text = "Accepter";
            this.btnAccepter.UseVisualStyleBackColor = false;
            this.btnAccepter.Click += new System.EventHandler(this.btnAccepter_Click);
            //
            // FormResponsable
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(860, 515);
            this.Controls.Add(this.btnAccepter);
            this.Controls.Add(this.btnRefuser);
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.dgvCommandes);
            this.Controls.Add(this.btnActualiser);
            this.Controls.Add(this.cbFiltre);
            this.Controls.Add(this.lblFiltre);
            this.Controls.Add(this.lblUtilisateur);
            this.Controls.Add(this.lblTitre);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormResponsable";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GSB - Espace responsable";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblUtilisateur;
        private System.Windows.Forms.Label lblFiltre;
        private System.Windows.Forms.ComboBox cbFiltre;
        private System.Windows.Forms.Button btnActualiser;
        private System.Windows.Forms.DataGridView dgvCommandes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPraticien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMedicament;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantite;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatut;
        private System.Windows.Forms.Button btnDeconnexion;
        private System.Windows.Forms.Button btnRefuser;
        private System.Windows.Forms.Button btnAccepter;
    }
}

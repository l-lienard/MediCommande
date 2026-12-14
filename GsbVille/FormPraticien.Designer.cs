namespace Mission1AP3
{
    partial class FormPraticien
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
            System.Windows.Forms.DataGridViewCellStyle styleCellules = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleDroite = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleTotal = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleHeure = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblUtilisateur = new System.Windows.Forms.Label();
            this.lblMedicament = new System.Windows.Forms.Label();
            this.cbMedicaments = new System.Windows.Forms.ComboBox();
            this.lblQuantite = new System.Windows.Forms.Label();
            this.numQuantite = new System.Windows.Forms.NumericUpDown();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.lblPanier = new System.Windows.Forms.Label();
            this.dgvPanier = new System.Windows.Forms.DataGridView();
            this.colMedicament = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colExpiration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            this.btnRetirer = new System.Windows.Forms.Button();
            this.btnValider = new System.Windows.Forms.Button();
            this.timerPanier = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.numQuantite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPanier)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitre
            //
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(95)))), ((int)(((byte)(158)))));
            this.lblTitre.Location = new System.Drawing.Point(18, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(217, 21);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Commander des médicaments";
            //
            // lblUtilisateur
            //
            this.lblUtilisateur.ForeColor = System.Drawing.Color.DimGray;
            this.lblUtilisateur.Location = new System.Drawing.Point(400, 18);
            this.lblUtilisateur.Name = "lblUtilisateur";
            this.lblUtilisateur.Size = new System.Drawing.Size(220, 18);
            this.lblUtilisateur.TabIndex = 1;
            this.lblUtilisateur.Text = "Connecté :";
            this.lblUtilisateur.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblMedicament
            //
            this.lblMedicament.AutoSize = true;
            this.lblMedicament.Location = new System.Drawing.Point(20, 55);
            this.lblMedicament.Name = "lblMedicament";
            this.lblMedicament.Size = new System.Drawing.Size(71, 15);
            this.lblMedicament.TabIndex = 2;
            this.lblMedicament.Text = "Médicament";
            //
            // cbMedicaments
            //
            this.cbMedicaments.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMedicaments.FormattingEnabled = true;
            this.cbMedicaments.Location = new System.Drawing.Point(20, 74);
            this.cbMedicaments.Name = "cbMedicaments";
            this.cbMedicaments.Size = new System.Drawing.Size(370, 23);
            this.cbMedicaments.TabIndex = 3;
            //
            // lblQuantite
            //
            this.lblQuantite.AutoSize = true;
            this.lblQuantite.Location = new System.Drawing.Point(400, 55);
            this.lblQuantite.Name = "lblQuantite";
            this.lblQuantite.Size = new System.Drawing.Size(53, 15);
            this.lblQuantite.TabIndex = 4;
            this.lblQuantite.Text = "Quantité";
            //
            // numQuantite
            //
            this.numQuantite.Location = new System.Drawing.Point(400, 74);
            this.numQuantite.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numQuantite.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantite.Name = "numQuantite";
            this.numQuantite.Size = new System.Drawing.Size(70, 23);
            this.numQuantite.TabIndex = 5;
            this.numQuantite.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // btnAjouter
            //
            this.btnAjouter.Location = new System.Drawing.Point(480, 73);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(140, 25);
            this.btnAjouter.TabIndex = 6;
            this.btnAjouter.Text = "Ajouter au panier";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            //
            // lblPanier
            //
            this.lblPanier.AutoSize = true;
            this.lblPanier.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPanier.Location = new System.Drawing.Point(20, 118);
            this.lblPanier.Name = "lblPanier";
            this.lblPanier.Size = new System.Drawing.Size(69, 15);
            this.lblPanier.TabIndex = 7;
            this.lblPanier.Text = "Mon panier";
            //
            // dgvPanier
            //
            this.dgvPanier.AllowUserToAddRows = false;
            this.dgvPanier.AllowUserToDeleteRows = false;
            this.dgvPanier.AllowUserToResizeRows = false;
            this.dgvPanier.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPanier.BackgroundColor = System.Drawing.Color.White;
            this.dgvPanier.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPanier.ColumnHeadersHeight = 28;
            this.dgvPanier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPanier.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMedicament,
            this.colQuantite,
            this.colTotal,
            this.colExpiration});
            styleCellules.BackColor = System.Drawing.Color.White;
            styleCellules.Font = new System.Drawing.Font("Segoe UI", 9F);
            styleCellules.ForeColor = System.Drawing.Color.Black;
            styleCellules.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(229)))), ((int)(((byte)(245)))));
            styleCellules.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvPanier.DefaultCellStyle = styleCellules;
            this.dgvPanier.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvPanier.Location = new System.Drawing.Point(20, 138);
            this.dgvPanier.MultiSelect = false;
            this.dgvPanier.Name = "dgvPanier";
            this.dgvPanier.ReadOnly = true;
            this.dgvPanier.RowHeadersVisible = false;
            this.dgvPanier.RowTemplate.Height = 26;
            this.dgvPanier.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPanier.Size = new System.Drawing.Size(600, 240);
            this.dgvPanier.TabIndex = 8;
            //
            // colMedicament
            //
            this.colMedicament.DataPropertyName = "Medicament";
            this.colMedicament.FillWeight = 50F;
            this.colMedicament.HeaderText = "Médicament";
            this.colMedicament.Name = "colMedicament";
            this.colMedicament.ReadOnly = true;
            //
            // colQuantite
            //
            this.colQuantite.DataPropertyName = "Quantite";
            styleDroite.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colQuantite.DefaultCellStyle = styleDroite;
            this.colQuantite.FillWeight = 15F;
            this.colQuantite.HeaderText = "Quantité";
            this.colQuantite.Name = "colQuantite";
            this.colQuantite.ReadOnly = true;
            //
            // colTotal
            //
            this.colTotal.DataPropertyName = "Total";
            styleTotal.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            styleTotal.Format = "0.00 €";
            this.colTotal.DefaultCellStyle = styleTotal;
            this.colTotal.FillWeight = 17F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            //
            // colExpiration
            //
            this.colExpiration.DataPropertyName = "DateExpiration";
            styleHeure.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            styleHeure.Format = "HH:mm";
            this.colExpiration.DefaultCellStyle = styleHeure;
            this.colExpiration.FillWeight = 18F;
            this.colExpiration.HeaderText = "Réservé jusqu\'à";
            this.colExpiration.Name = "colExpiration";
            this.colExpiration.ReadOnly = true;
            //
            // lblInfo
            //
            this.lblInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblInfo.Location = new System.Drawing.Point(20, 384);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(400, 32);
            this.lblInfo.TabIndex = 9;
            this.lblInfo.Text = "Les produits du panier sont réservés pendant 2 h. Sans validation, ils retournent en stock.";
            //
            // lblTotal
            //
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(430, 386);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(190, 20);
            this.lblTotal.TabIndex = 10;
            this.lblTotal.Text = "Total : 0,00 €";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnDeconnexion
            //
            this.btnDeconnexion.Location = new System.Drawing.Point(20, 428);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(110, 32);
            this.btnDeconnexion.TabIndex = 13;
            this.btnDeconnexion.Text = "Déconnexion";
            this.btnDeconnexion.UseVisualStyleBackColor = true;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);
            //
            // btnRetirer
            //
            this.btnRetirer.Location = new System.Drawing.Point(330, 428);
            this.btnRetirer.Name = "btnRetirer";
            this.btnRetirer.Size = new System.Drawing.Size(130, 32);
            this.btnRetirer.TabIndex = 11;
            this.btnRetirer.Text = "Retirer la ligne";
            this.btnRetirer.UseVisualStyleBackColor = true;
            this.btnRetirer.Click += new System.EventHandler(this.btnRetirer_Click);
            //
            // btnValider
            //
            this.btnValider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(95)))), ((int)(((byte)(158)))));
            this.btnValider.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnValider.FlatAppearance.BorderSize = 0;
            this.btnValider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValider.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnValider.ForeColor = System.Drawing.Color.White;
            this.btnValider.Location = new System.Drawing.Point(470, 428);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(150, 32);
            this.btnValider.TabIndex = 12;
            this.btnValider.Text = "Valider le panier";
            this.btnValider.UseVisualStyleBackColor = false;
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            //
            // timerPanier
            //
            this.timerPanier.Enabled = true;
            this.timerPanier.Interval = 60000;
            this.timerPanier.Tick += new System.EventHandler(this.timerPanier_Tick);
            //
            // FormPraticien
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(640, 478);
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.btnRetirer);
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.dgvPanier);
            this.Controls.Add(this.lblPanier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.numQuantite);
            this.Controls.Add(this.lblQuantite);
            this.Controls.Add(this.cbMedicaments);
            this.Controls.Add(this.lblMedicament);
            this.Controls.Add(this.lblUtilisateur);
            this.Controls.Add(this.lblTitre);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormPraticien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GSB - Espace praticien";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPanier)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblUtilisateur;
        private System.Windows.Forms.Label lblMedicament;
        private System.Windows.Forms.ComboBox cbMedicaments;
        private System.Windows.Forms.Label lblQuantite;
        private System.Windows.Forms.NumericUpDown numQuantite;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Label lblPanier;
        private System.Windows.Forms.DataGridView dgvPanier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMedicament;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantite;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExpiration;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnDeconnexion;
        private System.Windows.Forms.Button btnRetirer;
        private System.Windows.Forms.Button btnValider;
        private System.Windows.Forms.Timer timerPanier;
    }
}

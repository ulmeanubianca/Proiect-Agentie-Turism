namespace proiect
{
    partial class Form1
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tpClienti = new System.Windows.Forms.TabPage();
            this.dgvClienti = new System.Windows.Forms.DataGridView();
            this.colNume = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrenume = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBuget = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsClienti = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.modificaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stergeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbEmail = new System.Windows.Forms.TextBox();
            this.labelEmail = new System.Windows.Forms.Label();
            this.nudBugetDisponibil = new System.Windows.Forms.NumericUpDown();
            this.labelBugetDisponibil = new System.Windows.Forms.Label();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnAdaugaClient = new System.Windows.Forms.Button();
            this.chbFidel = new System.Windows.Forms.CheckBox();
            this.tbCnp = new System.Windows.Forms.TextBox();
            this.tbPrenume = new System.Windows.Forms.TextBox();
            this.tbNume = new System.Windows.Forms.TextBox();
            this.labelCnp = new System.Windows.Forms.Label();
            this.labelPrenume = new System.Windows.Forms.Label();
            this.labelNume = new System.Windows.Forms.Label();
            this.tpPachete = new System.Windows.Forms.TabPage();
            this.dgvServicii = new System.Windows.Forms.DataGridView();
            this.cmsServicii = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.modificaToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.stergeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.gbPachete = new System.Windows.Forms.GroupBox();
            this.btnStergePachet = new System.Windows.Forms.Button();
            this.nudCapacitate = new System.Windows.Forms.NumericUpDown();
            this.labelCapacitate = new System.Windows.Forms.Label();
            this.nudNrNopti = new System.Windows.Forms.NumericUpDown();
            this.labelNrNopti = new System.Windows.Forms.Label();
            this.btnAdaugaServiciu = new System.Windows.Forms.Button();
            this.lbFacilitati = new System.Windows.Forms.ListBox();
            this.btnAdaugaFacilitate = new System.Windows.Forms.Button();
            this.tbFacilitateNoua = new System.Windows.Forms.TextBox();
            this.nudRating = new System.Windows.Forms.NumericUpDown();
            this.nudPret = new System.Windows.Forms.NumericUpDown();
            this.labelFacilitati = new System.Windows.Forms.Label();
            this.labelRating = new System.Windows.Forms.Label();
            this.labelPret = new System.Windows.Forms.Label();
            this.labelTip = new System.Windows.Forms.Label();
            this.cbTip = new System.Windows.Forms.ComboBox();
            this.tbDestinatie = new System.Windows.Forms.TextBox();
            this.labelDestinatie = new System.Windows.Forms.Label();
            this.tpRezervari = new System.Windows.Forms.TabPage();
            this.labelRezervari = new System.Windows.Forms.Label();
            this.tbRezervari = new System.Windows.Forms.TextBox();
            this.nudDiscount = new System.Windows.Forms.NumericUpDown();
            this.labelDiscount = new System.Windows.Forms.Label();
            this.btnFinalizeaza = new System.Windows.Forms.Button();
            this.nudNrPersoane = new System.Windows.Forms.NumericUpDown();
            this.labelNrPersoane = new System.Windows.Forms.Label();
            this.labelDataPlecarii = new System.Windows.Forms.Label();
            this.dtpData = new System.Windows.Forms.DateTimePicker();
            this.labelPacheteRezervare = new System.Windows.Forms.Label();
            this.labelClientiRezervare = new System.Windows.Forms.Label();
            this.cbSelectieServiciu = new System.Windows.Forms.ComboBox();
            this.cbSelectieClient = new System.Windows.Forms.ComboBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fisierToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.txtToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.salveazaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.restaurareToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.binToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salvareToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.restaurareToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionareToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adaugaClientToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adaugaPachetTuristicToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rezervariToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rezervareNouaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.istoricRezervariToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fisierXMLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ep = new System.Windows.Forms.ErrorProvider(this.components);
            this.tpCharts = new System.Windows.Forms.TabPage();
            this.chartGrafice = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cbTipGrafic = new System.Windows.Forms.ComboBox();
            this.raportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imprimareToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.colDestinatie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPret = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNrNopti = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCapacitate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl.SuspendLayout();
            this.tpClienti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClienti)).BeginInit();
            this.cmsClienti.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBugetDisponibil)).BeginInit();
            this.tpPachete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicii)).BeginInit();
            this.cmsServicii.SuspendLayout();
            this.gbPachete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacitate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNrNopti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRating)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPret)).BeginInit();
            this.tpRezervari.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNrPersoane)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ep)).BeginInit();
            this.tpCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartGrafice)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tpClienti);
            this.tabControl.Controls.Add(this.tpPachete);
            this.tabControl.Controls.Add(this.tpRezervari);
            this.tabControl.Controls.Add(this.tpCharts);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 24);
            this.tabControl.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(600, 342);
            this.tabControl.TabIndex = 0;
            // 
            // tpClienti
            // 
            this.tpClienti.Controls.Add(this.dgvClienti);
            this.tpClienti.Controls.Add(this.groupBox1);
            this.tpClienti.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.tpClienti.Location = new System.Drawing.Point(4, 22);
            this.tpClienti.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpClienti.Name = "tpClienti";
            this.tpClienti.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpClienti.Size = new System.Drawing.Size(592, 316);
            this.tpClienti.TabIndex = 0;
            this.tpClienti.Text = "Clienti";
            this.tpClienti.UseVisualStyleBackColor = true;
            // 
            // dgvClienti
            // 
            this.dgvClienti.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClienti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClienti.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNume,
            this.colPrenume,
            this.colBuget});
            this.dgvClienti.ContextMenuStrip = this.cmsClienti;
            this.dgvClienti.Location = new System.Drawing.Point(290, 50);
            this.dgvClienti.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvClienti.Name = "dgvClienti";
            this.dgvClienti.ReadOnly = true;
            this.dgvClienti.RowHeadersWidth = 51;
            this.dgvClienti.RowTemplate.Height = 24;
            this.dgvClienti.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClienti.Size = new System.Drawing.Size(286, 228);
            this.dgvClienti.TabIndex = 7;
            this.dgvClienti.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClienti_CellClick);
            // 
            // colNume
            // 
            this.colNume.DataPropertyName = "Nume";
            this.colNume.HeaderText = "Nume";
            this.colNume.MinimumWidth = 6;
            this.colNume.Name = "colNume";
            this.colNume.ReadOnly = true;
            // 
            // colPrenume
            // 
            this.colPrenume.DataPropertyName = "Prenume";
            this.colPrenume.HeaderText = "Prenume";
            this.colPrenume.MinimumWidth = 6;
            this.colPrenume.Name = "colPrenume";
            this.colPrenume.ReadOnly = true;
            // 
            // colBuget
            // 
            this.colBuget.DataPropertyName = "BugetDisponibil";
            this.colBuget.HeaderText = "Buget";
            this.colBuget.MinimumWidth = 6;
            this.colBuget.Name = "colBuget";
            this.colBuget.ReadOnly = true;
            // 
            // cmsClienti
            // 
            this.cmsClienti.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsClienti.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.modificaToolStripMenuItem,
            this.stergeToolStripMenuItem});
            this.cmsClienti.Name = "cmsClienti";
            this.cmsClienti.Size = new System.Drawing.Size(122, 48);
            this.cmsClienti.Opening += new System.ComponentModel.CancelEventHandler(this.cmsClienti_Opening);
            // 
            // modificaToolStripMenuItem
            // 
            this.modificaToolStripMenuItem.Name = "modificaToolStripMenuItem";
            this.modificaToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.modificaToolStripMenuItem.Text = "Modifica";
            this.modificaToolStripMenuItem.Click += new System.EventHandler(this.modificaToolStripMenuItem_Click);
            // 
            // stergeToolStripMenuItem
            // 
            this.stergeToolStripMenuItem.Name = "stergeToolStripMenuItem";
            this.stergeToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.stergeToolStripMenuItem.Text = "Sterge";
            this.stergeToolStripMenuItem.Click += new System.EventHandler(this.stergeToolStripMenuItem_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbEmail);
            this.groupBox1.Controls.Add(this.labelEmail);
            this.groupBox1.Controls.Add(this.nudBugetDisponibil);
            this.groupBox1.Controls.Add(this.labelBugetDisponibil);
            this.groupBox1.Controls.Add(this.btnSterge);
            this.groupBox1.Controls.Add(this.btnAdaugaClient);
            this.groupBox1.Controls.Add(this.chbFidel);
            this.groupBox1.Controls.Add(this.tbCnp);
            this.groupBox1.Controls.Add(this.tbPrenume);
            this.groupBox1.Controls.Add(this.tbNume);
            this.groupBox1.Controls.Add(this.labelCnp);
            this.groupBox1.Controls.Add(this.labelPrenume);
            this.groupBox1.Controls.Add(this.labelNume);
            this.groupBox1.Location = new System.Drawing.Point(31, 33);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(299, 232);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Date client";
            // 
            // tbEmail
            // 
            this.tbEmail.Location = new System.Drawing.Point(56, 102);
            this.tbEmail.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Size = new System.Drawing.Size(76, 20);
            this.tbEmail.TabIndex = 13;
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Location = new System.Drawing.Point(5, 105);
            this.labelEmail.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(32, 13);
            this.labelEmail.TabIndex = 12;
            this.labelEmail.Text = "Email";
            // 
            // nudBugetDisponibil
            // 
            this.nudBugetDisponibil.Location = new System.Drawing.Point(102, 125);
            this.nudBugetDisponibil.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudBugetDisponibil.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudBugetDisponibil.Name = "nudBugetDisponibil";
            this.nudBugetDisponibil.Size = new System.Drawing.Size(90, 20);
            this.nudBugetDisponibil.TabIndex = 11;
            // 
            // labelBugetDisponibil
            // 
            this.labelBugetDisponibil.AutoSize = true;
            this.labelBugetDisponibil.Location = new System.Drawing.Point(5, 130);
            this.labelBugetDisponibil.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelBugetDisponibil.Name = "labelBugetDisponibil";
            this.labelBugetDisponibil.Size = new System.Drawing.Size(81, 13);
            this.labelBugetDisponibil.TabIndex = 10;
            this.labelBugetDisponibil.Text = "Buget disponibil";
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(133, 194);
            this.btnSterge.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(94, 19);
            this.btnSterge.TabIndex = 9;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnAdaugaClient
            // 
            this.btnAdaugaClient.Location = new System.Drawing.Point(16, 194);
            this.btnAdaugaClient.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAdaugaClient.Name = "btnAdaugaClient";
            this.btnAdaugaClient.Size = new System.Drawing.Size(94, 19);
            this.btnAdaugaClient.TabIndex = 7;
            this.btnAdaugaClient.Text = "Adauga";
            this.btnAdaugaClient.UseVisualStyleBackColor = true;
            this.btnAdaugaClient.Click += new System.EventHandler(this.btnAdaugaClient_Click);
            // 
            // chbFidel
            // 
            this.chbFidel.AutoSize = true;
            this.chbFidel.Location = new System.Drawing.Point(8, 164);
            this.chbFidel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chbFidel.Name = "chbFidel";
            this.chbFidel.Size = new System.Drawing.Size(74, 17);
            this.chbFidel.TabIndex = 6;
            this.chbFidel.Text = "Client fidel";
            this.chbFidel.UseVisualStyleBackColor = true;
            // 
            // tbCnp
            // 
            this.tbCnp.Location = new System.Drawing.Point(56, 74);
            this.tbCnp.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbCnp.MaxLength = 13;
            this.tbCnp.Name = "tbCnp";
            this.tbCnp.Size = new System.Drawing.Size(76, 20);
            this.tbCnp.TabIndex = 5;
            // 
            // tbPrenume
            // 
            this.tbPrenume.Location = new System.Drawing.Point(56, 49);
            this.tbPrenume.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbPrenume.Name = "tbPrenume";
            this.tbPrenume.Size = new System.Drawing.Size(76, 20);
            this.tbPrenume.TabIndex = 4;
            // 
            // tbNume
            // 
            this.tbNume.Location = new System.Drawing.Point(56, 26);
            this.tbNume.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbNume.Name = "tbNume";
            this.tbNume.Size = new System.Drawing.Size(76, 20);
            this.tbNume.TabIndex = 3;
            // 
            // labelCnp
            // 
            this.labelCnp.AutoSize = true;
            this.labelCnp.Location = new System.Drawing.Point(4, 79);
            this.labelCnp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelCnp.Name = "labelCnp";
            this.labelCnp.Size = new System.Drawing.Size(29, 13);
            this.labelCnp.TabIndex = 2;
            this.labelCnp.Text = "CNP";
            // 
            // labelPrenume
            // 
            this.labelPrenume.AutoSize = true;
            this.labelPrenume.Location = new System.Drawing.Point(4, 54);
            this.labelPrenume.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPrenume.Name = "labelPrenume";
            this.labelPrenume.Size = new System.Drawing.Size(49, 13);
            this.labelPrenume.TabIndex = 1;
            this.labelPrenume.Text = "Prenume";
            // 
            // labelNume
            // 
            this.labelNume.AutoSize = true;
            this.labelNume.Location = new System.Drawing.Point(5, 28);
            this.labelNume.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelNume.Name = "labelNume";
            this.labelNume.Size = new System.Drawing.Size(35, 13);
            this.labelNume.TabIndex = 0;
            this.labelNume.Text = "Nume";
            // 
            // tpPachete
            // 
            this.tpPachete.Controls.Add(this.dgvServicii);
            this.tpPachete.Controls.Add(this.gbPachete);
            this.tpPachete.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.tpPachete.Location = new System.Drawing.Point(4, 22);
            this.tpPachete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpPachete.Name = "tpPachete";
            this.tpPachete.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpPachete.Size = new System.Drawing.Size(592, 316);
            this.tpPachete.TabIndex = 1;
            this.tpPachete.Text = "Pachete turistice";
            this.tpPachete.UseVisualStyleBackColor = true;
            // 
            // dgvServicii
            // 
            this.dgvServicii.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvServicii.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServicii.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDestinatie,
            this.colPret,
            this.colNrNopti,
            this.colCapacitate});
            this.dgvServicii.ContextMenuStrip = this.cmsServicii;
            this.dgvServicii.Location = new System.Drawing.Point(280, 50);
            this.dgvServicii.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvServicii.Name = "dgvServicii";
            this.dgvServicii.ReadOnly = true;
            this.dgvServicii.RowHeadersWidth = 51;
            this.dgvServicii.RowTemplate.Height = 24;
            this.dgvServicii.Size = new System.Drawing.Size(308, 210);
            this.dgvServicii.TabIndex = 1;
            this.dgvServicii.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvServicii_CellClick);
            // 
            // cmsServicii
            // 
            this.cmsServicii.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsServicii.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.modificaToolStripMenuItem1,
            this.stergeToolStripMenuItem1});
            this.cmsServicii.Name = "cmsServicii";
            this.cmsServicii.Size = new System.Drawing.Size(122, 48);
            this.cmsServicii.Opening += new System.ComponentModel.CancelEventHandler(this.cmsServicii_Opening);
            // 
            // modificaToolStripMenuItem1
            // 
            this.modificaToolStripMenuItem1.Name = "modificaToolStripMenuItem1";
            this.modificaToolStripMenuItem1.Size = new System.Drawing.Size(121, 22);
            this.modificaToolStripMenuItem1.Text = "Modifica";
            this.modificaToolStripMenuItem1.Click += new System.EventHandler(this.modificaToolStripMenuItem1_Click);
            // 
            // stergeToolStripMenuItem1
            // 
            this.stergeToolStripMenuItem1.Name = "stergeToolStripMenuItem1";
            this.stergeToolStripMenuItem1.Size = new System.Drawing.Size(121, 22);
            this.stergeToolStripMenuItem1.Text = "Sterge";
            this.stergeToolStripMenuItem1.Click += new System.EventHandler(this.stergeToolStripMenuItem1_Click);
            // 
            // gbPachete
            // 
            this.gbPachete.Controls.Add(this.btnStergePachet);
            this.gbPachete.Controls.Add(this.nudCapacitate);
            this.gbPachete.Controls.Add(this.labelCapacitate);
            this.gbPachete.Controls.Add(this.nudNrNopti);
            this.gbPachete.Controls.Add(this.labelNrNopti);
            this.gbPachete.Controls.Add(this.btnAdaugaServiciu);
            this.gbPachete.Controls.Add(this.lbFacilitati);
            this.gbPachete.Controls.Add(this.btnAdaugaFacilitate);
            this.gbPachete.Controls.Add(this.tbFacilitateNoua);
            this.gbPachete.Controls.Add(this.nudRating);
            this.gbPachete.Controls.Add(this.nudPret);
            this.gbPachete.Controls.Add(this.labelFacilitati);
            this.gbPachete.Controls.Add(this.labelRating);
            this.gbPachete.Controls.Add(this.labelPret);
            this.gbPachete.Controls.Add(this.labelTip);
            this.gbPachete.Controls.Add(this.cbTip);
            this.gbPachete.Controls.Add(this.tbDestinatie);
            this.gbPachete.Controls.Add(this.labelDestinatie);
            this.gbPachete.Location = new System.Drawing.Point(22, 33);
            this.gbPachete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbPachete.Name = "gbPachete";
            this.gbPachete.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbPachete.Size = new System.Drawing.Size(317, 292);
            this.gbPachete.TabIndex = 0;
            this.gbPachete.TabStop = false;
            this.gbPachete.Text = "Pachete turistice";
            // 
            // btnStergePachet
            // 
            this.btnStergePachet.Location = new System.Drawing.Point(130, 258);
            this.btnStergePachet.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnStergePachet.Name = "btnStergePachet";
            this.btnStergePachet.Size = new System.Drawing.Size(84, 19);
            this.btnStergePachet.TabIndex = 19;
            this.btnStergePachet.Text = "Sterge";
            this.btnStergePachet.UseVisualStyleBackColor = true;
            this.btnStergePachet.Click += new System.EventHandler(this.btnStergePachet_Click);
            // 
            // nudCapacitate
            // 
            this.nudCapacitate.Location = new System.Drawing.Point(71, 158);
            this.nudCapacitate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudCapacitate.Name = "nudCapacitate";
            this.nudCapacitate.Size = new System.Drawing.Size(90, 20);
            this.nudCapacitate.TabIndex = 18;
            // 
            // labelCapacitate
            // 
            this.labelCapacitate.AutoSize = true;
            this.labelCapacitate.Location = new System.Drawing.Point(5, 163);
            this.labelCapacitate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelCapacitate.Name = "labelCapacitate";
            this.labelCapacitate.Size = new System.Drawing.Size(58, 13);
            this.labelCapacitate.TabIndex = 17;
            this.labelCapacitate.Text = "Capacitate";
            // 
            // nudNrNopti
            // 
            this.nudNrNopti.Location = new System.Drawing.Point(71, 112);
            this.nudNrNopti.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudNrNopti.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudNrNopti.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNrNopti.Name = "nudNrNopti";
            this.nudNrNopti.Size = new System.Drawing.Size(90, 20);
            this.nudNrNopti.TabIndex = 16;
            this.nudNrNopti.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelNrNopti
            // 
            this.labelNrNopti.AutoSize = true;
            this.labelNrNopti.Location = new System.Drawing.Point(5, 114);
            this.labelNrNopti.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelNrNopti.Name = "labelNrNopti";
            this.labelNrNopti.Size = new System.Drawing.Size(64, 13);
            this.labelNrNopti.TabIndex = 15;
            this.labelNrNopti.Text = "Numar nopti";
            // 
            // btnAdaugaServiciu
            // 
            this.btnAdaugaServiciu.Location = new System.Drawing.Point(26, 258);
            this.btnAdaugaServiciu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAdaugaServiciu.Name = "btnAdaugaServiciu";
            this.btnAdaugaServiciu.Size = new System.Drawing.Size(84, 19);
            this.btnAdaugaServiciu.TabIndex = 13;
            this.btnAdaugaServiciu.Text = "Adauga";
            this.btnAdaugaServiciu.UseVisualStyleBackColor = true;
            this.btnAdaugaServiciu.Click += new System.EventHandler(this.btnAdaugaServiciu_Click);
            // 
            // lbFacilitati
            // 
            this.lbFacilitati.FormattingEnabled = true;
            this.lbFacilitati.Location = new System.Drawing.Point(162, 188);
            this.lbFacilitati.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lbFacilitati.Name = "lbFacilitati";
            this.lbFacilitati.Size = new System.Drawing.Size(68, 56);
            this.lbFacilitati.TabIndex = 12;
            // 
            // btnAdaugaFacilitate
            // 
            this.btnAdaugaFacilitate.Location = new System.Drawing.Point(131, 188);
            this.btnAdaugaFacilitate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAdaugaFacilitate.Name = "btnAdaugaFacilitate";
            this.btnAdaugaFacilitate.Size = new System.Drawing.Size(19, 20);
            this.btnAdaugaFacilitate.TabIndex = 11;
            this.btnAdaugaFacilitate.Text = "+";
            this.btnAdaugaFacilitate.UseVisualStyleBackColor = true;
            this.btnAdaugaFacilitate.Click += new System.EventHandler(this.btnAdaugaFacilitate_Click);
            // 
            // tbFacilitateNoua
            // 
            this.tbFacilitateNoua.Location = new System.Drawing.Point(52, 188);
            this.tbFacilitateNoua.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbFacilitateNoua.Name = "tbFacilitateNoua";
            this.tbFacilitateNoua.Size = new System.Drawing.Size(76, 20);
            this.tbFacilitateNoua.TabIndex = 10;
            // 
            // nudRating
            // 
            this.nudRating.Location = new System.Drawing.Point(71, 135);
            this.nudRating.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudRating.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudRating.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudRating.Name = "nudRating";
            this.nudRating.Size = new System.Drawing.Size(90, 20);
            this.nudRating.TabIndex = 9;
            this.nudRating.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudPret
            // 
            this.nudPret.DecimalPlaces = 2;
            this.nudPret.Location = new System.Drawing.Point(71, 84);
            this.nudPret.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudPret.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudPret.Name = "nudPret";
            this.nudPret.Size = new System.Drawing.Size(90, 20);
            this.nudPret.TabIndex = 8;
            // 
            // labelFacilitati
            // 
            this.labelFacilitati.AutoSize = true;
            this.labelFacilitati.Location = new System.Drawing.Point(5, 191);
            this.labelFacilitati.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelFacilitati.Name = "labelFacilitati";
            this.labelFacilitati.Size = new System.Drawing.Size(45, 13);
            this.labelFacilitati.TabIndex = 7;
            this.labelFacilitati.Text = "Facilitati";
            // 
            // labelRating
            // 
            this.labelRating.AutoSize = true;
            this.labelRating.Location = new System.Drawing.Point(5, 140);
            this.labelRating.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRating.Name = "labelRating";
            this.labelRating.Size = new System.Drawing.Size(38, 13);
            this.labelRating.TabIndex = 5;
            this.labelRating.Text = "Rating";
            // 
            // labelPret
            // 
            this.labelPret.AutoSize = true;
            this.labelPret.Location = new System.Drawing.Point(5, 86);
            this.labelPret.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPret.Name = "labelPret";
            this.labelPret.Size = new System.Drawing.Size(26, 13);
            this.labelPret.TabIndex = 4;
            this.labelPret.Text = "Pret";
            // 
            // labelTip
            // 
            this.labelTip.AutoSize = true;
            this.labelTip.Location = new System.Drawing.Point(5, 58);
            this.labelTip.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTip.Name = "labelTip";
            this.labelTip.Size = new System.Drawing.Size(22, 13);
            this.labelTip.TabIndex = 3;
            this.labelTip.Text = "Tip";
            // 
            // cbTip
            // 
            this.cbTip.FormattingEnabled = true;
            this.cbTip.Items.AddRange(new object[] {
            "Sejur",
            "City Break",
            "Altu"});
            this.cbTip.Location = new System.Drawing.Point(71, 56);
            this.cbTip.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbTip.Name = "cbTip";
            this.cbTip.Size = new System.Drawing.Size(92, 21);
            this.cbTip.TabIndex = 2;
            // 
            // tbDestinatie
            // 
            this.tbDestinatie.Location = new System.Drawing.Point(71, 29);
            this.tbDestinatie.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbDestinatie.Name = "tbDestinatie";
            this.tbDestinatie.Size = new System.Drawing.Size(91, 20);
            this.tbDestinatie.TabIndex = 1;
            // 
            // labelDestinatie
            // 
            this.labelDestinatie.AutoSize = true;
            this.labelDestinatie.Location = new System.Drawing.Point(5, 29);
            this.labelDestinatie.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDestinatie.Name = "labelDestinatie";
            this.labelDestinatie.Size = new System.Drawing.Size(54, 13);
            this.labelDestinatie.TabIndex = 0;
            this.labelDestinatie.Text = "Destinatie";
            // 
            // tpRezervari
            // 
            this.tpRezervari.Controls.Add(this.labelRezervari);
            this.tpRezervari.Controls.Add(this.tbRezervari);
            this.tpRezervari.Controls.Add(this.nudDiscount);
            this.tpRezervari.Controls.Add(this.labelDiscount);
            this.tpRezervari.Controls.Add(this.btnFinalizeaza);
            this.tpRezervari.Controls.Add(this.nudNrPersoane);
            this.tpRezervari.Controls.Add(this.labelNrPersoane);
            this.tpRezervari.Controls.Add(this.labelDataPlecarii);
            this.tpRezervari.Controls.Add(this.dtpData);
            this.tpRezervari.Controls.Add(this.labelPacheteRezervare);
            this.tpRezervari.Controls.Add(this.labelClientiRezervare);
            this.tpRezervari.Controls.Add(this.cbSelectieServiciu);
            this.tpRezervari.Controls.Add(this.cbSelectieClient);
            this.tpRezervari.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.tpRezervari.Location = new System.Drawing.Point(4, 22);
            this.tpRezervari.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpRezervari.Name = "tpRezervari";
            this.tpRezervari.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpRezervari.Size = new System.Drawing.Size(592, 316);
            this.tpRezervari.TabIndex = 2;
            this.tpRezervari.Text = "Rezervari";
            this.tpRezervari.UseVisualStyleBackColor = true;
            // 
            // labelRezervari
            // 
            this.labelRezervari.AutoSize = true;
            this.labelRezervari.Location = new System.Drawing.Point(315, 28);
            this.labelRezervari.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRezervari.Name = "labelRezervari";
            this.labelRezervari.Size = new System.Drawing.Size(89, 13);
            this.labelRezervari.TabIndex = 15;
            this.labelRezervari.Text = "Rezervari salvate";
            // 
            // tbRezervari
            // 
            this.tbRezervari.Location = new System.Drawing.Point(317, 44);
            this.tbRezervari.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbRezervari.Multiline = true;
            this.tbRezervari.Name = "tbRezervari";
            this.tbRezervari.Size = new System.Drawing.Size(233, 240);
            this.tbRezervari.TabIndex = 13;
            // 
            // nudDiscount
            // 
            this.nudDiscount.Location = new System.Drawing.Point(19, 224);
            this.nudDiscount.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudDiscount.Name = "nudDiscount";
            this.nudDiscount.Size = new System.Drawing.Size(90, 20);
            this.nudDiscount.TabIndex = 12;
            // 
            // labelDiscount
            // 
            this.labelDiscount.AutoSize = true;
            this.labelDiscount.Location = new System.Drawing.Point(16, 202);
            this.labelDiscount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDiscount.Name = "labelDiscount";
            this.labelDiscount.Size = new System.Drawing.Size(49, 13);
            this.labelDiscount.TabIndex = 11;
            this.labelDiscount.Text = "Discount";
            // 
            // btnFinalizeaza
            // 
            this.btnFinalizeaza.Location = new System.Drawing.Point(80, 259);
            this.btnFinalizeaza.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnFinalizeaza.Name = "btnFinalizeaza";
            this.btnFinalizeaza.Size = new System.Drawing.Size(122, 24);
            this.btnFinalizeaza.TabIndex = 10;
            this.btnFinalizeaza.Text = "Finalizeaza rezervarea";
            this.btnFinalizeaza.UseVisualStyleBackColor = true;
            this.btnFinalizeaza.Click += new System.EventHandler(this.btnFinalizeaza_Click);
            // 
            // nudNrPersoane
            // 
            this.nudNrPersoane.Location = new System.Drawing.Point(18, 167);
            this.nudNrPersoane.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudNrPersoane.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudNrPersoane.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNrPersoane.Name = "nudNrPersoane";
            this.nudNrPersoane.Size = new System.Drawing.Size(90, 20);
            this.nudNrPersoane.TabIndex = 9;
            this.nudNrPersoane.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelNrPersoane
            // 
            this.labelNrPersoane.AutoSize = true;
            this.labelNrPersoane.Location = new System.Drawing.Point(16, 143);
            this.labelNrPersoane.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelNrPersoane.Name = "labelNrPersoane";
            this.labelNrPersoane.Size = new System.Drawing.Size(85, 13);
            this.labelNrPersoane.TabIndex = 7;
            this.labelNrPersoane.Text = "Numar persoane";
            // 
            // labelDataPlecarii
            // 
            this.labelDataPlecarii.AutoSize = true;
            this.labelDataPlecarii.Location = new System.Drawing.Point(16, 84);
            this.labelDataPlecarii.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDataPlecarii.Name = "labelDataPlecarii";
            this.labelDataPlecarii.Size = new System.Drawing.Size(66, 13);
            this.labelDataPlecarii.TabIndex = 5;
            this.labelDataPlecarii.Text = "Data plecarii";
            // 
            // dtpData
            // 
            this.dtpData.Location = new System.Drawing.Point(18, 109);
            this.dtpData.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpData.MinDate = new System.DateTime(2026, 4, 10, 0, 0, 0, 0);
            this.dtpData.Name = "dtpData";
            this.dtpData.Size = new System.Drawing.Size(151, 20);
            this.dtpData.TabIndex = 4;
            this.dtpData.ValueChanged += new System.EventHandler(this.dtpData_ValueChanged);
            // 
            // labelPacheteRezervare
            // 
            this.labelPacheteRezervare.AutoSize = true;
            this.labelPacheteRezervare.Location = new System.Drawing.Point(142, 28);
            this.labelPacheteRezervare.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPacheteRezervare.Name = "labelPacheteRezervare";
            this.labelPacheteRezervare.Size = new System.Drawing.Size(41, 13);
            this.labelPacheteRezervare.TabIndex = 3;
            this.labelPacheteRezervare.Text = "Servicii";
            // 
            // labelClientiRezervare
            // 
            this.labelClientiRezervare.AutoSize = true;
            this.labelClientiRezervare.Location = new System.Drawing.Point(16, 28);
            this.labelClientiRezervare.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelClientiRezervare.Name = "labelClientiRezervare";
            this.labelClientiRezervare.Size = new System.Drawing.Size(35, 13);
            this.labelClientiRezervare.TabIndex = 2;
            this.labelClientiRezervare.Text = "Clienti";
            // 
            // cbSelectieServiciu
            // 
            this.cbSelectieServiciu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSelectieServiciu.FormattingEnabled = true;
            this.cbSelectieServiciu.Location = new System.Drawing.Point(144, 44);
            this.cbSelectieServiciu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbSelectieServiciu.Name = "cbSelectieServiciu";
            this.cbSelectieServiciu.Size = new System.Drawing.Size(92, 21);
            this.cbSelectieServiciu.TabIndex = 1;
            // 
            // cbSelectieClient
            // 
            this.cbSelectieClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSelectieClient.FormattingEnabled = true;
            this.cbSelectieClient.Location = new System.Drawing.Point(18, 44);
            this.cbSelectieClient.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbSelectieClient.Name = "cbSelectieClient";
            this.cbSelectieClient.Size = new System.Drawing.Size(92, 21);
            this.cbSelectieClient.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fisierToolStripMenuItem1,
            this.gestionareToolStripMenuItem,
            this.rezervariToolStripMenuItem,
            this.fisierXMLToolStripMenuItem,
            this.raportToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(600, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip2";
            // 
            // fisierToolStripMenuItem1
            // 
            this.fisierToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.txtToolStripMenuItem1,
            this.binToolStripMenuItem});
            this.fisierToolStripMenuItem1.Name = "fisierToolStripMenuItem1";
            this.fisierToolStripMenuItem1.Size = new System.Drawing.Size(46, 20);
            this.fisierToolStripMenuItem1.Text = "Fisier";
            // 
            // txtToolStripMenuItem1
            // 
            this.txtToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salveazaToolStripMenuItem,
            this.restaurareToolStripMenuItem2});
            this.txtToolStripMenuItem1.Name = "txtToolStripMenuItem1";
            this.txtToolStripMenuItem1.Size = new System.Drawing.Size(91, 22);
            this.txtToolStripMenuItem1.Text = "txt";
            // 
            // salveazaToolStripMenuItem
            // 
            this.salveazaToolStripMenuItem.Name = "salveazaToolStripMenuItem";
            this.salveazaToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.salveazaToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.salveazaToolStripMenuItem.Text = "salvare";
            this.salveazaToolStripMenuItem.Click += new System.EventHandler(this.salveazaToolStripMenuItem_Click);
            // 
            // restaurareToolStripMenuItem2
            // 
            this.restaurareToolStripMenuItem2.Name = "restaurareToolStripMenuItem2";
            this.restaurareToolStripMenuItem2.Size = new System.Drawing.Size(150, 22);
            this.restaurareToolStripMenuItem2.Text = "restaurare";
            this.restaurareToolStripMenuItem2.Click += new System.EventHandler(this.restaurareToolStripMenuItem2_Click);
            // 
            // binToolStripMenuItem
            // 
            this.binToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salvareToolStripMenuItem2,
            this.restaurareToolStripMenuItem3});
            this.binToolStripMenuItem.Name = "binToolStripMenuItem";
            this.binToolStripMenuItem.Size = new System.Drawing.Size(91, 22);
            this.binToolStripMenuItem.Text = "bin";
            // 
            // salvareToolStripMenuItem2
            // 
            this.salvareToolStripMenuItem2.Name = "salvareToolStripMenuItem2";
            this.salvareToolStripMenuItem2.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.salvareToolStripMenuItem2.Size = new System.Drawing.Size(182, 22);
            this.salvareToolStripMenuItem2.Text = "salvare";
            this.salvareToolStripMenuItem2.Click += new System.EventHandler(this.salvareToolStripMenuItem2_Click);
            // 
            // restaurareToolStripMenuItem3
            // 
            this.restaurareToolStripMenuItem3.Name = "restaurareToolStripMenuItem3";
            this.restaurareToolStripMenuItem3.Size = new System.Drawing.Size(182, 22);
            this.restaurareToolStripMenuItem3.Text = "restaurare";
            this.restaurareToolStripMenuItem3.Click += new System.EventHandler(this.restaurareToolStripMenuItem3_Click);
            // 
            // gestionareToolStripMenuItem
            // 
            this.gestionareToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugaClientToolStripMenuItem,
            this.adaugaPachetTuristicToolStripMenuItem});
            this.gestionareToolStripMenuItem.Name = "gestionareToolStripMenuItem";
            this.gestionareToolStripMenuItem.Size = new System.Drawing.Size(75, 20);
            this.gestionareToolStripMenuItem.Text = "Gestionare";
            // 
            // adaugaClientToolStripMenuItem
            // 
            this.adaugaClientToolStripMenuItem.Name = "adaugaClientToolStripMenuItem";
            this.adaugaClientToolStripMenuItem.Size = new System.Drawing.Size(193, 22);
            this.adaugaClientToolStripMenuItem.Text = "Adauga client";
            this.adaugaClientToolStripMenuItem.Click += new System.EventHandler(this.adaugaClientToolStripMenuItem_Click);
            // 
            // adaugaPachetTuristicToolStripMenuItem
            // 
            this.adaugaPachetTuristicToolStripMenuItem.Name = "adaugaPachetTuristicToolStripMenuItem";
            this.adaugaPachetTuristicToolStripMenuItem.Size = new System.Drawing.Size(193, 22);
            this.adaugaPachetTuristicToolStripMenuItem.Text = "Adauga pachet turistic";
            this.adaugaPachetTuristicToolStripMenuItem.Click += new System.EventHandler(this.adaugaPachetTuristicToolStripMenuItem_Click);
            // 
            // rezervariToolStripMenuItem
            // 
            this.rezervariToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rezervareNouaToolStripMenuItem,
            this.istoricRezervariToolStripMenuItem});
            this.rezervariToolStripMenuItem.Name = "rezervariToolStripMenuItem";
            this.rezervariToolStripMenuItem.Size = new System.Drawing.Size(66, 20);
            this.rezervariToolStripMenuItem.Text = "Rezervari";
            // 
            // rezervareNouaToolStripMenuItem
            // 
            this.rezervareNouaToolStripMenuItem.Name = "rezervareNouaToolStripMenuItem";
            this.rezervareNouaToolStripMenuItem.Size = new System.Drawing.Size(154, 22);
            this.rezervareNouaToolStripMenuItem.Text = "Rezervare noua";
            this.rezervareNouaToolStripMenuItem.Click += new System.EventHandler(this.rezervareNouaToolStripMenuItem_Click);
            // 
            // istoricRezervariToolStripMenuItem
            // 
            this.istoricRezervariToolStripMenuItem.Name = "istoricRezervariToolStripMenuItem";
            this.istoricRezervariToolStripMenuItem.Size = new System.Drawing.Size(154, 22);
            this.istoricRezervariToolStripMenuItem.Text = "Istoric rezervari";
            this.istoricRezervariToolStripMenuItem.Click += new System.EventHandler(this.istoricRezervariToolStripMenuItem_Click);
            // 
            // fisierXMLToolStripMenuItem
            // 
            this.fisierXMLToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.importToolStripMenuItem,
            this.exportToolStripMenuItem});
            this.fisierXMLToolStripMenuItem.Name = "fisierXMLToolStripMenuItem";
            this.fisierXMLToolStripMenuItem.Size = new System.Drawing.Size(73, 20);
            this.fisierXMLToolStripMenuItem.Text = "Fisier XML";
            // 
            // importToolStripMenuItem
            // 
            this.importToolStripMenuItem.Name = "importToolStripMenuItem";
            this.importToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.importToolStripMenuItem.Text = "Import";
            this.importToolStripMenuItem.Click += new System.EventHandler(this.importToolStripMenuItem_Click);
            // 
            // exportToolStripMenuItem
            // 
            this.exportToolStripMenuItem.Name = "exportToolStripMenuItem";
            this.exportToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.exportToolStripMenuItem.Text = "Export";
            this.exportToolStripMenuItem.Click += new System.EventHandler(this.exportToolStripMenuItem_Click);
            // 
            // ep
            // 
            this.ep.ContainerControl = this;
            // 
            // tpCharts
            // 
            this.tpCharts.Controls.Add(this.cbTipGrafic);
            this.tpCharts.Controls.Add(this.chartGrafice);
            this.tpCharts.Location = new System.Drawing.Point(4, 22);
            this.tpCharts.Name = "tpCharts";
            this.tpCharts.Padding = new System.Windows.Forms.Padding(3);
            this.tpCharts.Size = new System.Drawing.Size(592, 316);
            this.tpCharts.TabIndex = 3;
            this.tpCharts.Text = "Grafice";
            this.tpCharts.UseVisualStyleBackColor = true;
            // 
            // chartGrafice
            // 
            chartArea6.Name = "ChartArea1";
            this.chartGrafice.ChartAreas.Add(chartArea6);
            legend6.Name = "Legend1";
            this.chartGrafice.Legends.Add(legend6);
            this.chartGrafice.Location = new System.Drawing.Point(52, 54);
            this.chartGrafice.Name = "chartGrafice";
            series6.ChartArea = "ChartArea1";
            series6.Legend = "Legend1";
            series6.Name = "Series1";
            this.chartGrafice.Series.Add(series6);
            this.chartGrafice.Size = new System.Drawing.Size(474, 216);
            this.chartGrafice.TabIndex = 0;
            this.chartGrafice.Text = "chart1";
            // 
            // cbTipGrafic
            // 
            this.cbTipGrafic.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbTipGrafic.FormattingEnabled = true;
            this.cbTipGrafic.Location = new System.Drawing.Point(3, 3);
            this.cbTipGrafic.Name = "cbTipGrafic";
            this.cbTipGrafic.Size = new System.Drawing.Size(586, 21);
            this.cbTipGrafic.TabIndex = 1;
            this.cbTipGrafic.SelectedIndexChanged += new System.EventHandler(this.cbTipGrafic_SelectedIndexChanged);
            // 
            // raportToolStripMenuItem
            // 
            this.raportToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.imprimareToolStripMenuItem});
            this.raportToolStripMenuItem.Name = "raportToolStripMenuItem";
            this.raportToolStripMenuItem.Size = new System.Drawing.Size(54, 20);
            this.raportToolStripMenuItem.Text = "Raport";
            // 
            // imprimareToolStripMenuItem
            // 
            this.imprimareToolStripMenuItem.Name = "imprimareToolStripMenuItem";
            this.imprimareToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.imprimareToolStripMenuItem.Text = "Imprimare";
            this.imprimareToolStripMenuItem.Click += new System.EventHandler(this.imprimareToolStripMenuItem_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage_1);
            // 
            // colDestinatie
            // 
            this.colDestinatie.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colDestinatie.DataPropertyName = "Destinatie";
            this.colDestinatie.HeaderText = "Destinatie";
            this.colDestinatie.MinimumWidth = 6;
            this.colDestinatie.Name = "colDestinatie";
            this.colDestinatie.ReadOnly = true;
            this.colDestinatie.Width = 79;
            // 
            // colPret
            // 
            this.colPret.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colPret.DataPropertyName = "PretNoapte";
            this.colPret.HeaderText = "Pret";
            this.colPret.MinimumWidth = 6;
            this.colPret.Name = "colPret";
            this.colPret.ReadOnly = true;
            this.colPret.Width = 51;
            // 
            // colNrNopti
            // 
            this.colNrNopti.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colNrNopti.DataPropertyName = "NrNopti";
            this.colNrNopti.HeaderText = "Nr nopti";
            this.colNrNopti.MinimumWidth = 6;
            this.colNrNopti.Name = "colNrNopti";
            this.colNrNopti.ReadOnly = true;
            this.colNrNopti.Width = 69;
            // 
            // colCapacitate
            // 
            this.colCapacitate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colCapacitate.DataPropertyName = "Capacitate";
            this.colCapacitate.HeaderText = "Capacitate";
            this.colCapacitate.MinimumWidth = 6;
            this.colCapacitate.Name = "colCapacitate";
            this.colCapacitate.ReadOnly = true;
            this.colCapacitate.Width = 83;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.menuStrip1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl.ResumeLayout(false);
            this.tpClienti.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClienti)).EndInit();
            this.cmsClienti.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBugetDisponibil)).EndInit();
            this.tpPachete.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicii)).EndInit();
            this.cmsServicii.ResumeLayout(false);
            this.gbPachete.ResumeLayout(false);
            this.gbPachete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacitate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNrNopti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRating)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPret)).EndInit();
            this.tpRezervari.ResumeLayout(false);
            this.tpRezervari.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNrPersoane)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ep)).EndInit();
            this.tpCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartGrafice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tpClienti;
        private System.Windows.Forms.TabPage tpPachete;
        private System.Windows.Forms.TabPage tpRezervari;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chbFidel;
        private System.Windows.Forms.TextBox tbCnp;
        private System.Windows.Forms.TextBox tbPrenume;
        private System.Windows.Forms.TextBox tbNume;
        private System.Windows.Forms.Label labelCnp;
        private System.Windows.Forms.Label labelPrenume;
        private System.Windows.Forms.Label labelNume;
        private System.Windows.Forms.DataGridView dgvClienti;
        private System.Windows.Forms.Button btnAdaugaClient;
        private System.Windows.Forms.GroupBox gbPachete;
        private System.Windows.Forms.Label labelDestinatie;
        private System.Windows.Forms.NumericUpDown nudPret;
        private System.Windows.Forms.Label labelFacilitati;
        private System.Windows.Forms.Label labelRating;
        private System.Windows.Forms.Label labelPret;
        private System.Windows.Forms.Label labelTip;
        private System.Windows.Forms.ComboBox cbTip;
        private System.Windows.Forms.TextBox tbDestinatie;
        private System.Windows.Forms.ComboBox cbSelectieServiciu;
        private System.Windows.Forms.ComboBox cbSelectieClient;
        private System.Windows.Forms.Label labelDataPlecarii;
        private System.Windows.Forms.DateTimePicker dtpData;
        private System.Windows.Forms.Label labelPacheteRezervare;
        private System.Windows.Forms.Label labelClientiRezervare;
        private System.Windows.Forms.Label labelNrPersoane;
        private System.Windows.Forms.Button btnFinalizeaza;
        private System.Windows.Forms.NumericUpDown nudNrPersoane;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.DataGridView dgvServicii;
        private System.Windows.Forms.ListBox lbFacilitati;
        private System.Windows.Forms.Button btnAdaugaFacilitate;
        private System.Windows.Forms.TextBox tbFacilitateNoua;
        private System.Windows.Forms.NumericUpDown nudRating;
        private System.Windows.Forms.Button btnAdaugaServiciu;
        private System.Windows.Forms.NumericUpDown nudBugetDisponibil;
        private System.Windows.Forms.Label labelBugetDisponibil;
        private System.Windows.Forms.TextBox tbEmail;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.NumericUpDown nudNrNopti;
        private System.Windows.Forms.Label labelNrNopti;
        private System.Windows.Forms.NumericUpDown nudCapacitate;
        private System.Windows.Forms.Label labelCapacitate;
        private System.Windows.Forms.NumericUpDown nudDiscount;
        private System.Windows.Forms.Label labelDiscount;
        private System.Windows.Forms.TextBox tbRezervari;
        private System.Windows.Forms.Button btnStergePachet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNume;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrenume;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBuget;
        private System.Windows.Forms.Label labelRezervari;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fisierToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem txtToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem salveazaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem restaurareToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem binToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salvareToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem restaurareToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem gestionareToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adaugaClientToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adaugaPachetTuristicToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rezervariToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rezervareNouaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem istoricRezervariToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsClienti;
        private System.Windows.Forms.ToolStripMenuItem modificaToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsServicii;
        private System.Windows.Forms.ToolStripMenuItem stergeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modificaToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem stergeToolStripMenuItem1;
        private System.Windows.Forms.ErrorProvider ep;
        private System.Windows.Forms.ToolStripMenuItem fisierXMLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportToolStripMenuItem;
        private System.Windows.Forms.TabPage tpCharts;
        private System.Windows.Forms.ComboBox cbTipGrafic;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGrafice;
        private System.Windows.Forms.ToolStripMenuItem raportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem imprimareToolStripMenuItem;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestinatie;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPret;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNrNopti;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapacitate;
    }
}


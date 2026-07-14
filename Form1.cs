using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace proiect
{
    public partial class Form1 : Form
    {
        Agentie agentie = new Agentie("Bia Travel"); //aici stocam toate datele aplicatiei
        private BindingSource bsBazaDateClienti = new BindingSource(); //legăm tabelele direct
        private BindingSource bsRezervari = new BindingSource();
        //;Connect Timeout=30"
        private SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\AgentieDB.mdf;Integrated Security=True");
        public Form1()
        {
            InitializeComponent();

            cbTip.DataSource = Enum.GetValues(typeof(TipServiciu)); //populez combobox-ul "tip" la pornire
            //pentru a lasa doar coloanele introduse de mine manual in datagridview (nu gasesc proprietatea in properties)
            dgvClienti.AutoGenerateColumns = false;
            dgvServicii.AutoGenerateColumns = false;

            // DATA BINDING PENTRU CLIENTI
            bsBazaDateClienti.DataSource = agentie.BazaDateClienti;
            dgvClienti.DataSource = bsBazaDateClienti;
            cbSelectieClient.DataSource = bsBazaDateClienti;
            cbSelectieClient.DisplayMember = "Nume";

            // DATA BINDING PENTRU SERVICII
            bsRezervari.DataSource = agentie.PacheteDisponibile;
            dgvServicii.DataSource = bsRezervari;
            cbSelectieServiciu.DataSource = bsRezervari; 
            cbSelectieServiciu.DisplayMember = "Destinatie";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AppDomain.CurrentDomain.SetData("DataDirectory",Path.GetDirectoryName(Application.ExecutablePath)); //pentru a merge pe orice calculator
            IncarcaDateDinBaza();
            cbTipGrafic.Items.Add("Venituri per destinatie (Bar)");
            cbTipGrafic.Items.Add("Distributia tipurilor de servicii (Pie)");
            cbTipGrafic.SelectedIndex = 0;
            dtpData.MinDate = DateTime.Today;
        }

        private void btnAdaugaFacilitate_Click(object sender, EventArgs e) //butonul '+'
        {
            if (!string.IsNullOrEmpty(tbFacilitateNoua.Text))
            {
                lbFacilitati.Items.Add(tbFacilitateNoua.Text);
                tbFacilitateNoua.Clear();
            }
        }

        private void RefreshUI()
        {
            //Sincronizam DataGridView-urile cu listele din memorie (pentru fisiere)
            dgvClienti.DataSource = null;
            dgvClienti.DataSource = agentie.BazaDateClienti;
            dgvClienti.AutoGenerateColumns = false; // pastrez coloanele introduse manual

            dgvServicii.DataSource = null;
            dgvServicii.DataSource = agentie.PacheteDisponibile;
            dgvServicii.AutoGenerateColumns = false;

            cbSelectieClient.DataSource = null;
            cbSelectieClient.DataSource = agentie.BazaDateClienti;
            cbSelectieClient.DisplayMember = "Nume";

            cbSelectieServiciu.DataSource = null;
            cbSelectieServiciu.DataSource = agentie.PacheteDisponibile;
            cbSelectieServiciu.DisplayMember = "Destinatie";
        }
        private void ClearServicii()
        {
            tbDestinatie.Clear();
            lbFacilitati.Items.Clear();
            nudPret.Value = nudPret.Minimum;
            nudNrNopti.Value = nudNrNopti.Minimum;
            nudRating.Value = nudRating.Minimum;
            nudCapacitate.Value = nudCapacitate.Minimum;
            cbTip.SelectedIndex = -1;
        }
        private void ClearClienti()
        {
            tbNume.Clear(); tbPrenume.Clear(); tbCnp.Clear(); tbEmail.Clear();
            nudBugetDisponibil.Value = nudBugetDisponibil.Minimum;
        }

        Turist turistDeEditat = null; //variabila globala pentru a tine minte ce editam (la modificare)

        private void btnAdaugaClient_Click(object sender, EventArgs e)
        {
            ep.Clear();
            if (string.IsNullOrWhiteSpace(tbNume.Text))
            {
                ep.SetError(tbNume, "Numele este obligatoriu!");
                return;
            }
            if (string.IsNullOrWhiteSpace(tbCnp.Text))
            {
                ep.SetError(tbCnp, "Cnp ul este obligatoriu!");
                return;
            }
            if (tbCnp.Text.Length != 13)
            {
                ep.SetError(tbCnp, "Introdu 13 cifre!");
                return;
            }
            try
            {
                connection.Open();
                if (turistDeEditat != null)
                {
                    //pentru baza de date --UPDATE
                    SqlCommand cmd = new SqlCommand("UPDATE Turist SET Nume=@nume, Prenume=@prenume, Email=@email, BugetDisponibil=@buget, EsteFidel=@fidel WHERE Cnp=@cnp", connection);
                    cmd.Parameters.AddWithValue("@cnp", tbCnp.Text);
                    cmd.Parameters.AddWithValue("@nume", tbNume.Text);
                    cmd.Parameters.AddWithValue("@prenume", tbPrenume.Text);
                    cmd.Parameters.AddWithValue("@email", tbEmail.Text);
                    cmd.Parameters.AddWithValue("@buget", (decimal)nudBugetDisponibil.Value);
                    cmd.Parameters.AddWithValue("@fidel", chbFidel.Checked);
                    cmd.ExecuteNonQuery();

                    turistDeEditat = null;
                    btnAdaugaClient.Text = "Adauga";
                }
                else
                {
                    //pentru baza de date --INSERT
                    SqlCommand cmd = new SqlCommand("INSERT INTO Turist (Cnp, Nume, Prenume, Email, BugetDisponibil, EsteFidel) VALUES (@cnp, @nume, @prenume, @email, @buget, @fidel)", connection);
                    cmd.Parameters.AddWithValue("@cnp", tbCnp.Text);
                    cmd.Parameters.AddWithValue("@nume", tbNume.Text);
                    cmd.Parameters.AddWithValue("@prenume", tbPrenume.Text);
                    cmd.Parameters.AddWithValue("@email", tbEmail.Text);
                    cmd.Parameters.AddWithValue("@buget", (decimal)nudBugetDisponibil.Value);
                    cmd.Parameters.AddWithValue("@fidel", chbFidel.Checked);
                    cmd.ExecuteNonQuery();
                }
                connection.Close();
                IncarcaDateDinBaza();
                ClearClienti();
            }
            catch (Exception ex)
            {
                if (connection.State == ConnectionState.Open) connection.Close();
                MessageBox.Show(ex.Message, "Eroare neprevazuta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        Serviciu serviciuDeEditat = null;
        private void btnAdaugaServiciu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbDestinatie.Text))
            {
                ep.SetError(tbDestinatie, "Destinatia este obligatorie!");
                return;
            }
            try
            {
                connection.Open();
                if (serviciuDeEditat != null)
                {
                    //pentru baza de date --UPDATE
                    // Unim facilitățile selectate dintr-un ListBox/TextBox într-un string (ex: "WiFi,Piscina,AllInclusive")
                    string facilitatiString = string.Join(",", lbFacilitati.Items.Cast<string>());
                    SqlCommand cmd = new SqlCommand("UPDATE Serviciu SET Tip=@tip, PretNoapte=@pret, NrNopti=@nopti, Rating=@rating, Capacitate=@capacitate, Facilitati=@fac WHERE Destinatie=@dest", connection);
                    cmd.Parameters.AddWithValue("@dest", tbDestinatie.Text);
                    cmd.Parameters.AddWithValue("@tip", cbTip.Text);
                    cmd.Parameters.AddWithValue("@pret", (decimal)nudPret.Value);
                    cmd.Parameters.AddWithValue("@nopti", (int)nudNrNopti.Value);
                    cmd.Parameters.AddWithValue("@rating", (int)nudRating.Value);
                    cmd.Parameters.AddWithValue("@capacitate", (int)nudCapacitate.Value);
                    cmd.Parameters.AddWithValue("@fac", facilitatiString);
                    cmd.ExecuteNonQuery();

                    serviciuDeEditat = null;
                    btnAdaugaServiciu.Text = "Adauga";
                }
                else
                {
                    //pentru baza de date --INSERT
                    string[] facilitati = lbFacilitati.Items.Cast<string>().ToArray();

                    // Construim serviciul cu facilitati goale, apoi le setam prin indexator
                    Serviciu s = new Serviciu(tbDestinatie.Text, (TipServiciu)cbTip.SelectedItem,
                        (decimal)nudPret.Value, (int)nudNrNopti.Value,
                        (int)nudRating.Value, (int)nudCapacitate.Value,
                        new string[facilitati.Length]); // vector gol, de lungimea corecta

                    for (int i = 0; i < facilitati.Length; i++)
                    {
                        s[i] = facilitati[i];
                    }
                    string facilitatiString = string.Join(",", s.Facilitati);

                    SqlCommand cmd = new SqlCommand("INSERT INTO Serviciu (Destinatie, Tip, PretNoapte, NrNopti, Rating, Capacitate, Facilitati) VALUES (@dest, @tip, @pret, @nopti, @rating, @capacitate, @fac)", connection);
                    cmd.Parameters.AddWithValue("@dest", s.Destinatie);
                    cmd.Parameters.AddWithValue("@tip", s.Tip.ToString());
                    cmd.Parameters.AddWithValue("@pret", s.PretNoapte);
                    cmd.Parameters.AddWithValue("@nopti", s.NrNopti);
                    cmd.Parameters.AddWithValue("@rating", s.Rating);
                    cmd.Parameters.AddWithValue("@capacitate", s.Capacitate);
                    cmd.Parameters.AddWithValue("@fac", facilitatiString);
                    cmd.ExecuteNonQuery();
                }
                connection.Close();
                IncarcaDateDinBaza();
                ClearServicii();
            }
            catch (Exception ex)
            {
                if (connection.State == ConnectionState.Open) connection.Close();
                MessageBox.Show(ex.Message, "Eroare neprevazuta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFinalizeaza_Click(object sender, EventArgs e)
        {
            try
            {
                Turist tSelectat = (Turist)cbSelectieClient.SelectedItem;
                Serviciu sSelectat = (Serviciu)cbSelectieServiciu.SelectedItem;

                if(tSelectat == null || sSelectat == null)
                {
                    MessageBox.Show("Alegeti atat un client cat si un serviciu");
                    return;
                }

                Tranzactie tr = new Tranzactie();
                tr.Client = tSelectat;
                tr.PachetAles = sSelectat;
                tr.DataPlecarii = dtpData.Value.Date;
                tr.NrPersoane = (int)nudNrPersoane.Value;
                tr.Discount = (float)nudDiscount.Value;

                tr.verificaDisponibilitate();
                tr.validareBuget();

                //incepe partea pentru baza de date
                connection.Open();

                string query = "INSERT INTO Tranzactie (CnpTurist, Destinatie, DataPlecarii, NrPersoane, Discount, PretTotal) " +
                               "VALUES (@cnp, @dest, @data, @nrPers, @disc, @pretTotal)";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@cnp", tr.Client.Cnp);
                cmd.Parameters.AddWithValue("@dest", tr.PachetAles.Destinatie);
                cmd.Parameters.AddWithValue("@data", tr.DataPlecarii);
                cmd.Parameters.AddWithValue("@nrPers", tr.NrPersoane);
                cmd.Parameters.AddWithValue("@disc", tr.Discount);
                cmd.Parameters.AddWithValue("@pretTotal", tr.CalculeazaCost());

                cmd.ExecuteNonQuery();

                string updateClientSql = "UPDATE Turist SET BugetDisponibil = BugetDisponibil - @cost WHERE Cnp = @cnp";
                using (SqlCommand cmdClient = new SqlCommand(updateClientSql, connection))
                {
                    cmdClient.Parameters.AddWithValue("@cost", tr.CalculeazaCost());
                    cmdClient.Parameters.AddWithValue("@cnp", tSelectat.Cnp);
                    cmdClient.ExecuteNonQuery();
                }

                string updateServiciuSql = "UPDATE Serviciu SET Capacitate = Capacitate - @nrPers WHERE Destinatie = @dest";
                using (SqlCommand cmdServiciu = new SqlCommand(updateServiciuSql, connection))
                {
                    cmdServiciu.Parameters.AddWithValue("@nrPers", tr.NrPersoane);
                    cmdServiciu.Parameters.AddWithValue("@dest", sSelectat.Destinatie);
                    cmdServiciu.ExecuteNonQuery();
                }

                IncarcaDateDinBaza();
                IncarcaGrafice();
                connection.Close();

                agentie.RealizeazaVanzare(tr);
                MessageBox.Show("Rezervare realizata!!!!");
                IncarcaDateDinBaza();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                nudNrPersoane.Value = nudNrPersoane.Minimum;
                nudDiscount.Value = nudDiscount.Minimum;
            }
        }
        private void btnSterge_Click(object sender, EventArgs e) //buton sterge client
        {
            if (dgvClienti.CurrentRow == null) return;
            System.Data.DataRowView rowView = (System.Data.DataRowView)dgvClienti.CurrentRow.DataBoundItem;
            string cnpTurist = rowView["Cnp"].ToString();

            DialogResult result = MessageBox.Show("Sigur vrei sa-l stergi?", "Confirmare", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    connection.Open();

                    SqlCommand cmdRez = new SqlCommand("DELETE FROM Tranzactie WHERE CnpTurist = @cnp", connection);
                    cmdRez.Parameters.AddWithValue("@cnp", cnpTurist);
                    cmdRez.ExecuteNonQuery();

                    SqlCommand cmdCl = new SqlCommand("DELETE FROM Turist WHERE Cnp = @cnp", connection);
                    cmdCl.Parameters.AddWithValue("@cnp", cnpTurist);
                    cmdCl.ExecuteNonQuery();

                    connection.Close();

                    IncarcaDateDinBaza();
                    MessageBox.Show("Turistul și rezervările sale au fost șterse!");

                }
                catch (Exception ex)
                {
                    if (connection.State == ConnectionState.Open) connection.Close();
                    MessageBox.Show("Eroare la ștergere: " + ex.Message);
                }
            }
            ClearClienti();
        }
        private void dgvClienti_CellClick(object sender, DataGridViewCellEventArgs e) //pentru modificarea datelor clienti
        {
            if(dgvClienti.DataSource is DataTable)
            {
                if (dgvClienti.CurrentRow == null) return;
            
            System.Data.DataRowView rowView = (System.Data.DataRowView)dgvClienti.CurrentRow.DataBoundItem;

            turistDeEditat = new Turist();
            turistDeEditat.Nume = rowView["Nume"].ToString();
            turistDeEditat.Prenume = rowView["Prenume"].ToString();
            turistDeEditat.Cnp = rowView["Cnp"].ToString();
            turistDeEditat.Email = rowView["Email"].ToString();
            turistDeEditat.BugetDisponibil = Convert.ToDecimal(rowView["BugetDisponibil"]);
            turistDeEditat.EsteFidel = Convert.ToBoolean(rowView["EsteFidel"]);

            tbNume.Text = turistDeEditat.Nume;
            tbPrenume.Text = turistDeEditat.Prenume;
            tbCnp.Text = turistDeEditat.Cnp;
            tbEmail.Text = turistDeEditat.Email;
            nudBugetDisponibil.Value = (decimal)turistDeEditat.BugetDisponibil;
            chbFidel.Checked = turistDeEditat.EsteFidel;

            }
            else
            {
                if (dgvClienti.CurrentRow == null) return;
                Turist t = (Turist)dgvClienti.CurrentRow.DataBoundItem;
                tbNume.Text = t.Nume;
                tbPrenume.Text = t.Prenume;
                tbCnp.Text = t.Cnp;
                tbEmail.Text = t.Email;
                nudBugetDisponibil.Value = (decimal)t.BugetDisponibil;
                chbFidel.Checked = t.EsteFidel;
            }

            btnAdaugaClient.Text = "Salveaza";
        }

        private void btnStergePachet_Click(object sender, EventArgs e) //buton sterge serviciu
        {
            if (dgvServicii.CurrentRow == null) return;
            System.Data.DataRowView rowView = (System.Data.DataRowView)dgvServicii.CurrentRow.DataBoundItem;
            string destinatieServiciu = rowView["Destinatie"].ToString();

            DialogResult result = MessageBox.Show("Sigur vrei sa-l stergi?", "Confirmare", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    connection.Open();

                    SqlCommand cmdRez = new SqlCommand("DELETE FROM Tranzactie WHERE Destinatie = @dest", connection);
                    cmdRez.Parameters.AddWithValue("@dest", destinatieServiciu);
                    cmdRez.ExecuteNonQuery();

                    SqlCommand cmdServ = new SqlCommand("DELETE FROM Serviciu WHERE Destinatie = @dest", connection);
                    cmdServ.Parameters.AddWithValue("@dest", destinatieServiciu);
                    cmdServ.ExecuteNonQuery();

                    connection.Close();

                    IncarcaDateDinBaza();
                    MessageBox.Show("Pachetul turistic a fost șters cu succes!");
                }
                catch (Exception ex)
                {
                    if (connection.State == ConnectionState.Open) connection.Close();
                    MessageBox.Show("Eroare la ștergere: " + ex.Message);
                }
            }
            ClearServicii();
        }

        private void dgvServicii_CellClick(object sender, DataGridViewCellEventArgs e) //pentru a modifica serviciul
        {
            if (dgvServicii.DataSource is DataTable) // date din SQL
            {
                if (dgvServicii.CurrentRow == null) return;
                System.Data.DataRowView rowView = (System.Data.DataRowView)dgvServicii.CurrentRow.DataBoundItem;

                string[] facs = rowView["Facilitati"].ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                TipServiciu tipEnum = (TipServiciu)Enum.Parse(typeof(TipServiciu), rowView["Tip"].ToString());

                serviciuDeEditat = new Serviciu(
                    rowView["Destinatie"].ToString(),
                    tipEnum,
                    Convert.ToDecimal(rowView["PretNoapte"]),
                    Convert.ToInt32(rowView["NrNopti"]),
                    Convert.ToInt32(rowView["Rating"]),
                    Convert.ToInt32(rowView["Capacitate"]),
                    facs
                );
                tbDestinatie.Text = serviciuDeEditat.Destinatie;
                cbTip.SelectedItem = serviciuDeEditat.Tip;
                nudPret.Value = serviciuDeEditat.PretNoapte;
                nudRating.Value = serviciuDeEditat.Rating;
                nudNrNopti.Value = serviciuDeEditat.NrNopti;
                nudCapacitate.Value = serviciuDeEditat.Capacitate;
                lbFacilitati.Items.Clear();
                foreach (string facilitate in serviciuDeEditat.Facilitati)
                {
                    lbFacilitati.Items.Add(facilitate);
                }
            }
            else
            {
                if (dgvServicii.CurrentRow == null) return;
                Serviciu s = (Serviciu)dgvServicii.CurrentRow.DataBoundItem;
                tbDestinatie.Text = s.Destinatie;
                cbTip.SelectedItem = s.Tip;
                nudPret.Value = s.PretNoapte;
                nudRating.Value = s.Rating;
                nudNrNopti.Value = s.NrNopti;
                nudCapacitate.Value = s.Capacitate;
                lbFacilitati.Items.Clear();
                foreach (string facilitate in s.Facilitati)
                {
                    lbFacilitati.Items.Add(facilitate);
                }
            }
            btnAdaugaServiciu.Text = "Salveaza";
        }

        private void salveazaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "(*.txt)|*.txt";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                StreamWriter sw = new StreamWriter(saveFileDialog1.FileName);
                foreach (Tranzactie tr in agentie.RezervariEfectuate)
                {
                    sw.WriteLine(tr.ToString());
                }
                sw.Close();
                MessageBox.Show($"S-a salvat fisierul {saveFileDialog1.FileName}");
            }
        }

        private void restaurareToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "(*.txt)|*.txt";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                StreamReader sr = new StreamReader(openFileDialog1.FileName);
                tbRezervari.Text = sr.ReadToEnd();
                sr.Close();
            }
            IncarcaDateDinBaza();
        }

        private void salvareToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Fisiere Binare (*.dat)|*.dat";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        BinaryFormatter bf = new BinaryFormatter();

                        // BindingList nu poate fi serializat si il transformam în liste normale serializabile
                        DateProiect dateDeSalvat = new DateProiect();
                        dateDeSalvat.Clienti = new List<Turist>(agentie.BazaDateClienti);
                        dateDeSalvat.Rezervari = new List<Tranzactie>(agentie.RezervariEfectuate);
                        dateDeSalvat.Servicii = new List<Serviciu>(agentie.PacheteDisponibile);

                        bf.Serialize(fs, dateDeSalvat);
                        MessageBox.Show("Datele au fost salvate binar cu succes!", "Salvare", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la salvare: " + ex.Message);
                }
            }
        }

        private void restaurareToolStripMenuItem3_Click(object sender, EventArgs e)
        { 
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Fisiere Binare (*.dat)|*.dat" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (FileStream fs = new FileStream(ofd.FileName, FileMode.Open))
                    {
                        BinaryFormatter bf = new BinaryFormatter();
                        DateProiect cutieDate = (DateProiect)bf.Deserialize(fs);

                        agentie.BazaDateClienti.Clear();
                        agentie.RezervariEfectuate.Clear();
                        agentie.PacheteDisponibile.Clear();

                        // Punem noile obiecte direct în BindingList ca să se updateze interfața instant
                        foreach (var t in cutieDate.Clienti) agentie.BazaDateClienti.Add(t);
                        foreach (var r in cutieDate.Rezervari) agentie.RezervariEfectuate.Add(r);
                        foreach (var s in cutieDate.Servicii) agentie.PacheteDisponibile.Add(s);

                        tbRezervari.Clear();
                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine("=== REZERVĂRI RESTAURATE DIN FIȘIER BINAR ===");
                        sb.AppendLine();

                        foreach (var rez in agentie.RezervariEfectuate)
                        {
                            sb.AppendLine($"Client: {rez.Client.Nume} {rez.Client.Prenume}");
                            sb.AppendLine($"Destinație: {rez.PachetAles.Destinatie}");
                            sb.AppendLine($"Persoane: {rez.NrPersoane} | Discount: {rez.Discount}%");
                            sb.AppendLine($"Cost Total: {rez.CalculeazaCost()} LEI");
                            sb.AppendLine(new string('-', 40));
                        }

                        tbRezervari.Text = sb.ToString();

                        //pentru ca atunci cand import sa nu mai arate datele din baza de date ci ce am avut eu in fisier
                        RefreshUI();

                        MessageBox.Show("Datele au fost restaurate cu succes în aplicație!", "Succes");
                    }
                }
                catch (Exception ex) { MessageBox.Show("Eroare la restaurare: " + ex.Message); }
            }
        }

        //pentru menustrip
        private void adaugaClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAdaugaClient_Click(sender, e);
        }

        private void adaugaPachetTuristicToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAdaugaServiciu_Click(sender, e);
        }

        private void rezervareNouaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnFinalizeaza_Click(sender, e);
        }

        private void istoricRezervariToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Cere utilizatorului CNP-ul direct într-o mini-fereastră pop-up
            IncarcaDateDinBaza(); //sincronizare inainte de cautare
            string cnpCautat = Interaction.InputBox(
                "Introdu CNP-ul clientului pentru a-i vedea istoricul:",
                "Căutare Istoric Rezervări",
                "");

            if (string.IsNullOrWhiteSpace(cnpCautat))
                return;

            Turist turistGasit = null;
            foreach (var t in agentie.BazaDateClienti)
            {
                if (t.Cnp == cnpCautat)
                {
                    turistGasit = t;
                    break;
                }
            }

            if (turistGasit == null)
            {
                MessageBox.Show("Nu s-a găsit niciun client cu acest CNP în baza de date!", "Client inexistent", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<Tranzactie> istoricClient = agentie.GetIstoricTurist(cnpCautat);

            if (istoricClient.Count == 0)
            {
                MessageBox.Show($"Clientul {turistGasit.Nume} {turistGasit.Prenume} există, dar nu are nicio rezervare efectuată.", "Fără rezervări", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string numeComplet = turistGasit.Nume + " " + turistGasit.Prenume;
            FormIstoric frmIstoric = new FormIstoric(istoricClient, numeComplet);

            frmIstoric.ShowDialog();
        }

        private void cmsClienti_Opening(object sender, CancelEventArgs e)
        {
            //aici se afla unde a dat utilizatorul click dreapta
            Point mouse = dgvClienti.PointToClient(Control.MousePosition);
            DataGridView.HitTestInfo hit = dgvClienti.HitTest(mouse.X, mouse.Y);

            if (hit.RowIndex >= 0) //daca s a dat click pe un rand valid
            {
                //se selecteaza automat randul respectiv
                dgvClienti.ClearSelection();
                dgvClienti.Rows[hit.RowIndex].Selected = true;
                dgvClienti.CurrentCell = dgvClienti.Rows[hit.RowIndex].Cells[0];
            }
            else
            {
                e.Cancel = true; //daca da click pe spatiu gol se ascunde meniul
            }
        }

        private void modificaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAdaugaClient_Click(sender, e);
        }

        private void stergeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnSterge_Click(sender, e);
        }

        private void cmsServicii_Opening(object sender, CancelEventArgs e)
        {
            //aici se afla unde a dat utilizatorul click dreapta
            Point mouse = dgvServicii.PointToClient(Control.MousePosition);
            DataGridView.HitTestInfo hit = dgvServicii.HitTest(mouse.X, mouse.Y);

            if (hit.RowIndex >= 0) //daca s a dat click pe un rand valid
            {
                //se selecteaza automat randul respectiv
                dgvServicii.ClearSelection();
                dgvServicii.Rows[hit.RowIndex].Selected = true;
                dgvServicii.CurrentCell = dgvServicii.Rows[hit.RowIndex].Cells[0];
            }
            else
            {
                e.Cancel = true; //daca da click pe spatiu gol se ascunde meniul
            }
        }

        private void modificaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            btnAdaugaServiciu_Click(sender, e);
        }

        private void stergeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            btnStergePachet_Click(sender, e);
        }

        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Fisiere XML (*.xml)|*.xml" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DateProiect cutieDate = new DateProiect();

                    cutieDate.Clienti = new List<Turist>(agentie.BazaDateClienti);

                    //Convertim Serviciu -> ServiciuXML pentru a ocoli IEnumerable
                    foreach (Serviciu s in agentie.PacheteDisponibile)
                    {
                        cutieDate.ServiciiXML.Add(new ServiciuXML
                        {
                            Destinatie = s.Destinatie,
                            Tip = s.Tip,            
                            PretNoapte = s.PretNoapte,
                            NrNopti = s.NrNopti,
                            Rating = s.Rating,    
                            Capacitate = s.Capacitate, 
                            Facilitati = s.Facilitati   
                        });
                    }

                    foreach (var r in agentie.RezervariEfectuate)
                    {
                        cutieDate.RezervariXML.Add(new TranzactieXML
                        {
                            IdRezervare = r.IdRezervare,
                            CnpClient = r.Client.Cnp,
                            DestinatieServiciu = r.PachetAles.Destinatie,
                            DataPlecarii = r.DataPlecarii,
                            NrPersoane = r.NrPersoane,
                            Discount = r.Discount
                        });
                    }

                    //Serializăm tot containerul ca un singur obiect
                    XmlSerializer xs = new XmlSerializer(typeof(DateProiect));
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        xs.Serialize(sw, cutieDate);
                    }

                    MessageBox.Show("Toate datele agenției au fost exportate în XML!", "Succes XML");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la export XML: " + ex.Message);
                }
            }
        }

        private void importToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Fisiere XML (*.xml)|*.xml" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    XmlSerializer xs = new XmlSerializer(typeof(DateProiect));
                    using (StreamReader sr = new StreamReader(ofd.FileName))
                    {
                        DateProiect dateIncarcate = (DateProiect)xs.Deserialize(sr);

                        agentie.BazaDateClienti.Clear();
                        agentie.RezervariEfectuate.Clear();
                        agentie.PacheteDisponibile.Clear();

                        foreach (var t in dateIncarcate.Clienti) agentie.BazaDateClienti.Add(t);

                        foreach (var sXml in dateIncarcate.ServiciiXML)
                        {
                            Serviciu sReal = new Serviciu(
                                sXml.Destinatie,   
                                sXml.Tip,        
                                sXml.PretNoapte,  
                                sXml.NrNopti,     
                                sXml.Rating,      
                                sXml.Capacitate,  
                                sXml.Facilitati   
                            );

                            agentie.PacheteDisponibile.Add(sReal);
                        }

                        foreach (var r in dateIncarcate.RezervariXML)
                        {
                            Serviciu sReal = agentie.PacheteDisponibile
                                .FirstOrDefault(x => x.Destinatie == r.DestinatieServiciu);
                            Turist tReal = agentie.BazaDateClienti
                                .FirstOrDefault(x => x.Cnp == r.CnpClient);

                            if (sReal != null && tReal != null)
                            {
                                Tranzactie tr = new Tranzactie(r.IdRezervare, tReal, sReal,
                                                                r.DataPlecarii, r.NrPersoane, r.Discount);
                                agentie.RezervariEfectuate.Add(tr);
                            }
                        }

                        tbRezervari.Clear();
                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine("=== REZERVĂRI RESTAURATE DIN XML ===");
                        sb.AppendLine();

                        foreach (var rez in agentie.RezervariEfectuate)
                        {
                            sb.AppendLine($"Client: {rez.Client.Nume} {rez.Client.Prenume}");
                            sb.AppendLine($"Destinație: {rez.PachetAles.Destinatie}");
                            sb.AppendLine($"Persoane: {rez.NrPersoane} | Discount: {rez.Discount}%");
                            sb.AppendLine($"Cost Total: {rez.CalculeazaCost()} LEI");
                            sb.AppendLine(new string('-', 40));
                        }

                        tbRezervari.Text = sb.ToString();
                        //pentru ca atunci cand import sa nu mai arate datele din baza de date ci ce am avut eu in fisier
                       RefreshUI();

                        MessageBox.Show("Toate datele și istoricul rezervărilor au fost restaurate din XML!", "Succes Import XML");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la import XML: " + ex.Message);
                }
            }
        }

        private void IncarcaDateDinBaza()
        {
            try
            {
                if (connection.State == ConnectionState.Closed) connection.Open();
                //pentru clienti
                SqlDataAdapter adapterClienti = new SqlDataAdapter("SELECT * FROM Turist", connection);
                DataTable dtClienti = new DataTable();
                adapterClienti.Fill(dtClienti);
                dgvClienti.DataSource = dtClienti; 

                // Sincronizam lista din memorie pentru restul aplicatiei
                agentie.BazaDateClienti.Clear();
                foreach (DataRow row in dtClienti.Rows)
                {
                    Turist t = new Turist(
                        Convert.ToDecimal(row["BugetDisponibil"]),
                        Convert.ToBoolean(row["EsteFidel"]),
                        row["Nume"].ToString(),
                        row["Prenume"].ToString(),
                        row["Cnp"].ToString(),
                        row["Email"].ToString()
                    );
                    agentie.BazaDateClienti.Add(t);
                }

                //pentru servicii
                SqlDataAdapter adapterServicii = new SqlDataAdapter("SELECT * FROM Serviciu", connection);
                DataTable dtServicii = new DataTable();
                adapterServicii.Fill(dtServicii);
                dgvServicii.DataSource = dtServicii;

                agentie.PacheteDisponibile.Clear();
                foreach (DataRow row in dtServicii.Rows)
                {
                    string[] facs = row["Facilitati"].ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    TipServiciu tipEnum = (TipServiciu)Enum.Parse(typeof(TipServiciu), row["Tip"].ToString());

                    Serviciu s = new Serviciu(
                        row["Destinatie"].ToString(),
                        tipEnum,
                        Convert.ToDecimal(row["PretNoapte"]),
                        Convert.ToInt32(row["NrNopti"]),
                        Convert.ToInt32(row["Rating"]),
                        Convert.ToInt32(row["Capacitate"]),
                        facs
                    );
                    agentie.PacheteDisponibile.Add(s);
                }

                //pt rezervari
                SqlDataAdapter adapterTranzactii = new SqlDataAdapter("SELECT * FROM Tranzactie", connection);
                DataTable dtTranzactii = new DataTable();
                adapterTranzactii.Fill(dtTranzactii);

                agentie.RezervariEfectuate.Clear();

                StringBuilder sbRezervari = new StringBuilder();
                sbRezervari.AppendLine("--- LISTA REZERVĂRI EFECTUATE ---");
                sbRezervari.AppendLine();

                foreach (DataRow row in dtTranzactii.Rows)
                {
                    int id = Convert.ToInt32(row["IdRezervare"]);
                    string cnp = row["CnpTurist"].ToString();
                    string dest = row["Destinatie"].ToString();
                    DateTime data = Convert.ToDateTime(row["DataPlecarii"]);
                    int nrPers = Convert.ToInt32(row["NrPersoane"]);
                    float disc = Convert.ToSingle(row["Discount"]);

                    Turist tAsociat = agentie.BazaDateClienti.FirstOrDefault(x => x.Cnp == cnp);
                    Serviciu sAsociat = agentie.PacheteDisponibile.FirstOrDefault(x => x.Destinatie == dest);

                    if (tAsociat != null && sAsociat != null)
                    {
                        Tranzactie tr = new Tranzactie(id, tAsociat, sAsociat, data, nrPers, disc);
                        agentie.RezervariEfectuate.Add(tr);

                        sbRezervari.AppendLine($"Rezervare ID: {id}");
                        sbRezervari.AppendLine($"  Client: {tAsociat.Nume} {tAsociat.Prenume} (CNP: {cnp})");
                        sbRezervari.AppendLine($"  Destinație: {dest}");
                        sbRezervari.AppendLine($"  Data Plecării: {data.ToShortDateString()}");
                        sbRezervari.AppendLine($"  Persoane: {nrPers} | Discount aplicat: {disc}%");
                        sbRezervari.AppendLine($"  Preț Total Calculat: {tr.CalculeazaCost()} RON");
                        sbRezervari.AppendLine(new string('-', 40));
                    }
                }

                tbRezervari.Text = sbRezervari.ToString();

                connection.Close();
            }
            catch (Exception ex)
            {
                if (connection.State == ConnectionState.Open) connection.Close();
                MessageBox.Show("Eroare la încărcarea datelor: " + ex.Message);
            }
        }
        private void IncarcaGrafice()
        {
            chartGrafice.Series.Clear();
            chartGrafice.Titles.Clear();

            if (cbTipGrafic.SelectedIndex == 0)
            {
                chartGrafice.Titles.Add("Venituri per destinatie (RON)");
                chartGrafice.ChartAreas[0].AxisX.Title = "Destinatie";
                chartGrafice.ChartAreas[0].AxisY.Title = "Venituri (RON)";
                chartGrafice.ChartAreas[0].AxisX.LabelStyle.Angle = -45;

                var series = new System.Windows.Forms.DataVisualization.Charting.Series("Venituri");
                series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
                series.Color = Color.SteelBlue;
                series.IsValueShownAsLabel = true;

                string query = "SELECT Destinatie, SUM(PretTotal) AS Total FROM Tranzactie GROUP BY Destinatie ORDER BY Total DESC";
                SqlCommand cmd = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    series.Points.AddXY(reader["Destinatie"].ToString(), Convert.ToDecimal(reader["Total"]));
                }
                reader.Close();
                connection.Close();

                chartGrafice.Series.Add(series);
            }
            else
            {
                chartGrafice.Titles.Add("Distributia tipurilor de servicii");

                var series = new System.Windows.Forms.DataVisualization.Charting.Series("Tipuri");
                series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
                series["PieLabelStyle"] = "Outside";
                series.IsValueShownAsLabel = true;
                series.Label = "#PERCENT{P0} (#VAL)\n#AXISLABEL";

                string query = "SELECT Tip, COUNT(*) AS Nr FROM Serviciu GROUP BY Tip";
                SqlCommand cmd = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    series.Points.AddXY(reader["Tip"].ToString(), Convert.ToInt32(reader["Nr"]));
                }
                reader.Close();
                connection.Close();

                chartGrafice.Series.Add(series);
            }
        }

        private void cbTipGrafic_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                IncarcaGrafice();
            }
            catch (Exception ex)
            {
                if (connection.State == ConnectionState.Open) connection.Close();
                MessageBox.Show(ex.Message, "Eroare grafic", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void printDocument1_PrintPage_1(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;

            Font fontTitlu = new Font("Arial", 16, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 11, FontStyle.Bold);
            Font fontRand = new Font("Arial", 10, FontStyle.Regular);
            Font fontTotal = new Font("Arial", 11, FontStyle.Bold);

            // TITLU 
            g.DrawString("Agentie Turistica - Raport Rezervari", fontTitlu, Brushes.Black, x, y);
            y += 30;
            g.DrawString("Data: " + DateTime.Now.ToString("dd.MM.yyyy"), fontRand, Brushes.Black, x, y);
            y += 25;

            //ANTET TABEL
            float colNume = 200;
            float colDest = 160;
            float colData = 120;
            float colPers = 90;
            float colPret = 110;
            float latimeTabel = colNume + colDest + colData + colPers + colPret;
            float inaltimeRand = 22;
            float yStartTabel = y;

            g.FillRectangle(Brushes.DarkGray, x, y, latimeTabel, inaltimeRand);
            g.DrawString("Client", fontHeader, Brushes.White, x + 4, y + 2);
            g.DrawString("Destinatie", fontHeader, Brushes.White, x + colNume + 4, y + 2);
            g.DrawString("Data plecarii", fontHeader, Brushes.White, x + colNume + colDest + 4, y + 2);
            g.DrawString("Persoane", fontHeader, Brushes.White, x + colNume + colDest + colData + 4, y + 2);
            g.DrawString("Pret (RON)", fontHeader, Brushes.White, x + colNume + colDest + colData + colPers + 4, y + 2);
            y += inaltimeRand;

            //RANDURI DIN BAZA DE DATE
            decimal total = 0;
            connection.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT tu.Nume + ' ' + tu.Prenume AS Client, t.Destinatie, t.DataPlecarii, t.NrPersoane, t.PretTotal " +
                "FROM Tranzactie t INNER JOIN Turist tu ON t.CnpTurist = tu.Cnp " +
                "ORDER BY t.DataPlecarii DESC", connection);
            SqlDataReader reader = cmd.ExecuteReader();

            int i = 0;
            while (reader.Read())
            {
                // alternare culori randuri
                Brush fundal = (i % 2 == 0) ? Brushes.White : new SolidBrush(Color.FromArgb(240, 240, 240));
                g.FillRectangle(fundal, x, y, latimeTabel, inaltimeRand);

                g.DrawString(reader["Client"].ToString(), fontRand, Brushes.Black, x + 4, y + 2);
                g.DrawString(reader["Destinatie"].ToString(), fontRand, Brushes.Black, x + colNume + 4, y + 2);
                g.DrawString(Convert.ToDateTime(reader["DataPlecarii"]).ToString("dd.MM.yyyy"), fontRand, Brushes.Black, x + colNume + colDest + 4, y + 2);
                g.DrawString(reader["NrPersoane"].ToString(), fontRand, Brushes.Black, x + colNume + colDest + colData + 4, y + 2);
                g.DrawString(Convert.ToDecimal(reader["PretTotal"]).ToString("N2"), fontRand, Brushes.Black, x + colNume + colDest + colData + colPers + 4, y + 2);

                g.DrawLine(Pens.Gray, x, y + inaltimeRand, x + latimeTabel, y + inaltimeRand);
                total += Convert.ToDecimal(reader["PretTotal"]);
                y += inaltimeRand;
                i++;
            }
            reader.Close();
            connection.Close();

            // ONTUR EXTERIOR TABEL
            float inaltimeTotala = inaltimeRand * (i + 1); // +1 pentru antet
            g.DrawRectangle(Pens.Black, x, yStartTabel, latimeTabel, inaltimeTotala);

            //TOTAL
            y += 10;
            g.DrawString("Total venituri: " + total.ToString("N2") + " RON", fontTotal, Brushes.Black, x, y);

            e.HasMorePages = false;
        }
        private void imprimareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printDocument1.DefaultPageSettings.Landscape = true; 
            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = printDocument1;
                preview.Width = 800;
                preview.Height = 650;
                preview.Text = "Previzualizare raport rezervari";
                preview.ShowDialog();
            }
        }

        private void dtpData_ValueChanged(object sender, EventArgs e)
        {
            if (dtpData.Value.Date < DateTime.Today)
            {
                dtpData.Value = DateTime.Today;
                MessageBox.Show("Nu puteti selecta o data din trecut!", "Data invalida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using FiskalniEPSON;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FiskalniDATECS
{
    public partial class frmMainFiskalni : Form
    {

        StreamWriter SW;
        Encoding encOutput = null;
        string year = DateTime.Now.Year.ToString();
        List<Kupac> kupci;

        public frmMainFiskalni()
        {
            InitializeComponent();
        }

        private void frmMainFiskalni_Load(object sender, EventArgs e)
        {
            txtIznos.Select();
            txtBrojRacuna.Text = FiskalniEPSON.Properties.Settings.Default.BrojRacuna.ToString();
            txtFiskalniBr.Text = FiskalniEPSON.Properties.Settings.Default.BrojFiskalni.ToString();
            txtBrojReklamiranog.Text = FiskalniEPSON.Properties.Settings.Default.BrojReklamirani.ToString();
            dtpDatum.Value = DateTime.Now;
            txtNazivFisk.Text = txtBrojRacuna.Text + "-" + year;
            txtNazivKupca.Text = FiskalniEPSON.Properties.Settings.Default.KupacNaziv.ToString();
            txtGrad.Text = FiskalniEPSON.Properties.Settings.Default.KupacGrad.ToString();
            txtAdresa.Text = FiskalniEPSON.Properties.Settings.Default.KupacAdresa.ToString();
            txtPostanski.Text = FiskalniEPSON.Properties.Settings.Default.KupacZip.ToString();
            txtIDbroj.Text = FiskalniEPSON.Properties.Settings.Default.KupacId.ToString();
            txtDirektoriji.Text = FiskalniEPSON.Properties.Settings.Default.Direktoriji;
            string putanjaCSV = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "kupci.csv");
            kupci = ucitajCSV(putanjaCSV);
            cbKupac.DataSource = kupci;
            cbKupac.DisplayMember = "Naziv";  // Prikazuje samo naziv u ComboBoxu
            cbKupac.ValueMember = "IdBroj";   // Koristi id kao vrednost
            cbKupac.SelectedIndex = -1;
        }

        private void btnCancle_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnFiskalizuj_Click(object sender, EventArgs e)
        {
            if (rbPonuda.Checked == true)
            {
                MessageBox.Show("Ne mozete fiskalizirati ponudu!", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                rbPonuda.Focus();
                return;
            }
            if (txtIznos.Text == "" || txtBrojRacuna.Text == "" || txtNazivFisk.Text == "")
            {
                MessageBox.Show("Iznos ili broj računa nije unesen.", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIznos.Focus();
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;
                string direktoriji = txtDirektoriji.Text.Trim();

                if (!Directory.Exists(@direktoriji + @"\Temp"))
                {
                    Directory.CreateDirectory(@direktoriji + @"\Temp");
                }

                if (!Directory.Exists(@direktoriji + @"\Odgovor"))
                {
                    Directory.CreateDirectory(@direktoriji + @"\Odgovor");
                }
                int brojRacuna = int.Parse(txtBrojRacuna.Text.Trim());
                
                string stringFiskalniLocal = @direktoriji + @"\racun_" + brojRacuna + ".eln";
                string filePathIzvrsni = @direktoriji + @"\Temp\racun_" + brojRacuna + ".eln";
                string filePathOdgovor = @direktoriji + @"\Odgovor\racun_" + brojRacuna + ".eln";

                encOutput = Encoding.BigEndianUnicode;
                SW = new StreamWriter(stringFiskalniLocal, false, encOutput);

                //dodavanje footera
                //otvaranje računa
                if (rbFiskalni.Checked == true)
                {
                    SW.WriteLine("N,1,______,_,__;");
                }
                else
                {
                    SW.WriteLine("K,1,______,_,__;" + txtBrojReklamiranog.Text.Trim() + ";");
                }

                decimal popust = decimal.Parse(txtRabat.Text.Trim());
                decimal MPCzaok = decimal.Parse(txtIznos.Text.Trim());
                decimal kol = decimal.Parse(txtKolicina.Text.Trim());

                string stopaPdv = "";
                if (rbStopaA.Checked == true)
                {
                    stopaPdv = "A";
                }
                if (rbStopaE.Checked == true)
                {
                    stopaPdv = "E";
                }
                if (rbStopaJ.Checked == true)
                {
                    stopaPdv = "J";
                }
                if (rbStopaK.Checked == true)
                {
                    stopaPdv = "K";
                }

                if (popust > 0)
                {
                    SW.WriteLine("S,1,______,_,__;+;" + txtNazivFisk.Text + ";" + String.Format("{0:0.00}", MPCzaok).Replace(",", ".") + ";" + kol.ToString().Replace(",", ".") + ";" + stopaPdv + ";0;" + brojRacuna + ";-" + popust.ToString().Replace(",", ".") + ";");
                }
                else
                {
                    SW.WriteLine("S,1,______,_,__;+;" + txtNazivFisk.Text + ";" + String.Format("{0:0.00}", MPCzaok).Replace(",", ".") + ";" + kol.ToString().Replace(",", ".") + ";" + stopaPdv + ";0;" + brojRacuna + ";");
                }

                string kupac = "";
                if (rbImaKupac.Checked == true)
                {
                    if (txtNazivKupca.Text == "" || txtGrad.Text == "" || txtAdresa.Text == "" || txtPostanski.Text == "" || txtIDbroj.Text == "")
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Niste upisali sve podatke!!!", "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNazivKupca.Focus();
                        SW.Close();
                        return;
                    }

                    decimal provjera = 0;
                    if (!decimal.TryParse(txtPostanski.Text, out provjera))
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Poštanski broj nije ispravno unesen", "Graška!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPostanski.Focus();
                        SW.Close();
                        return;
                    }

                    if (!decimal.TryParse(txtIDbroj.Text, out provjera))
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("ID broj nije ispravno unesen", "Graška!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtIDbroj.Focus();
                        SW.Close();
                        return;
                    }

                    if (txtIDbroj.Text.Length < 13)
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("ID broj ne može biti manji od 13", "Graška!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtIDbroj.Focus();
                        SW.Close();
                        return;
                    }
                    kupac = txtIDbroj.Text.Trim() + ";" + txtNazivKupca.Text.Trim() + ";" + txtAdresa.Text.Trim() + ";" + txtPostanski.Text.Trim() + ";" + txtGrad.Text.Trim() + ";";
                }
                string nacinPlacanja = "";
                if (rbGotovina.Checked == true)
                {
                    nacinPlacanja = "P";
                }
                if (rbKartica.Checked == true)
                {
                    nacinPlacanja = "D";
                }
                if (rbVirman.Checked == true)
                {
                    nacinPlacanja = "V";
                }
                if (rbCek.Checked == true)
                {
                    nacinPlacanja = "C";
                }
                SW.WriteLine("T,1,______,_,__;" + nacinPlacanja + ";" + kupac);
                SW.Close();

                if (File.Exists(stringFiskalniLocal))
                {
                    File.Move(stringFiskalniLocal, filePathIzvrsni);
                    System.Threading.Thread.Sleep(5000);
                    this.Cursor = Cursors.Default;
                }
                else
                {
                    MessageBox.Show("Ne postoji file: " + stringFiskalniLocal, "Graška!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                if (File.Exists(filePathOdgovor))
                {
                    string line;
                    string lastLine = "";
                    string text = "";
                    StreamReader file = null;
                    file = new StreamReader(filePathOdgovor);

                    while ((line = file.ReadLine()) != null)
                    {
                        text += line + "\n";
                        lastLine = line;

                        if (line.Contains(",ER;"))
                        {
                            this.Cursor = Cursors.Default;
                            MessageBox.Show("Greška u stavci računa: \n" + lastLine + "", "Greška!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    if (lastLine.Contains("BF:"))
                    {
                        int brojFisk = 0;
                        string[] fiskBroj = lastLine.Split(':');
                        int.TryParse(fiskBroj[1], out brojFisk);
                        file.Close();
                        FiskalniEPSON.Properties.Settings.Default.BrojRacuna = ++brojRacuna;
                        FiskalniEPSON.Properties.Settings.Default.BrojFiskalni = brojFisk;
                        txtFiskalniBr.Text = brojFisk.ToString();
                        MessageBox.Show("Fiskalni račun: " + brojFisk, "Uspješno!!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (lastLine.Contains("RF:"))
                    {
                        int brojFisk = 0;
                        string[] fiskBroj = lastLine.Split(':');
                        int.TryParse(fiskBroj[1], out brojFisk);
                        file.Close();
                        FiskalniEPSON.Properties.Settings.Default.BrojReklamirani = brojFisk;
                        MessageBox.Show("Reklamirani račun: " + brojFisk, "Uspješno!!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Došlo je do greške: \n" + lastLine + "", "Greška!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        file.Close();
                    }
                    FiskalniEPSON.Properties.Settings.Default.KupacNaziv = txtNazivKupca.Text;
                    FiskalniEPSON.Properties.Settings.Default.KupacGrad = txtGrad.Text;
                    FiskalniEPSON.Properties.Settings.Default.KupacAdresa = txtAdresa.Text;
                    FiskalniEPSON.Properties.Settings.Default.KupacZip = txtPostanski.Text;
                    FiskalniEPSON.Properties.Settings.Default.KupacId = txtIDbroj.Text;
                    FiskalniEPSON.Properties.Settings.Default.Save();
                    btnPrintA4_Click(sender, e);
                    frmMainFiskalni_Load(sender, e);
                }
                else
                {
                    //File.Delete(filePathIzvrsni);
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Datoteka odgovor nije ispravan ili ne postoji.\nProvjerite da li je uključen fiskalni printer!!!", "Greška!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }            
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPrintA4_Click(object sender, EventArgs e)
        {
            if (txtIznos.Text == "" || txtBrojRacuna.Text == "" || txtNazivFisk.Text == "" || txtIDbroj.Text == "")
            {
                MessageBox.Show("Iznos, broj, id nije unesen.", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIznos.Focus();
                return;
            }
            ReportDocument cryRpt = new ReportDocument();
            string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "faktura.rpt");
            string direktoriji = txtDirektoriji.Text.Trim();
            string path = @direktoriji + @"\Racuni\";

            ParameterFields paramFields = new ParameterFields();
            ParameterField paramField1 = new ParameterField();
            ParameterDiscreteValue paramValue1 = new ParameterDiscreteValue();

            paramField1.Name = "komitent";
            paramValue1.Value = txtNazivKupca.Text;
            paramField1.CurrentValues.Add(paramValue1);
            paramFields.Add(paramField1);

            ParameterField paramField2 = new ParameterField();
            ParameterDiscreteValue paramValue2 = new ParameterDiscreteValue();

            paramField2.Name = "komitentGrad";
            paramValue2.Value = txtGrad.Text;
            paramField2.CurrentValues.Add(paramValue2);
            paramFields.Add(paramField2);

            ParameterField paramField3 = new ParameterField();
            ParameterDiscreteValue paramValue3 = new ParameterDiscreteValue();

            paramField3.Name = "komitentAdresa";
            paramValue3.Value = txtAdresa.Text;
            paramField3.CurrentValues.Add(paramValue3);
            paramFields.Add(paramField3);

            ParameterField paramField4 = new ParameterField();
            ParameterDiscreteValue paramValue4 = new ParameterDiscreteValue();

            paramField4.Name = "komitentId";
            paramValue4.Value = txtIDbroj.Text;
            paramField4.CurrentValues.Add(paramValue4);
            paramFields.Add(paramField4);

            ParameterField paramField13 = new ParameterField();
            ParameterDiscreteValue paramValue13 = new ParameterDiscreteValue();

            paramField13.Name = "komitentPdv";
            paramValue13.Value = txtIDbroj.Text.Remove(0,1);
            paramField13.CurrentValues.Add(paramValue13);
            paramFields.Add(paramField13);

            ParameterField paramField5 = new ParameterField();
            ParameterDiscreteValue paramValue5 = new ParameterDiscreteValue();

            paramField5.Name = "brojRacuna";
            paramValue5.Value = txtNazivFisk.Text;
            paramField5.CurrentValues.Add(paramValue5);
            paramFields.Add(paramField5);

            ParameterField paramField6 = new ParameterField();
            ParameterDiscreteValue paramValue6 = new ParameterDiscreteValue();

            paramField6.Name = "fiskalniBroj";
            paramValue6.Value = txtFiskalniBr.Text;
            paramField6.CurrentValues.Add(paramValue6);
            paramFields.Add(paramField6);

            ParameterField paramField7 = new ParameterField();
            ParameterDiscreteValue paramValue7 = new ParameterDiscreteValue();

            paramField7.Name = "nazivUsluge";
            paramValue7.Value = txtUsluga.Text;
            paramField7.CurrentValues.Add(paramValue7);
            paramFields.Add(paramField7);

            ParameterField paramField8 = new ParameterField();
            ParameterDiscreteValue paramValue8 = new ParameterDiscreteValue();

            paramField8.Name = "kolicina";
            paramValue8.Value = decimal.Parse(txtKolicina.Text);
            paramField8.CurrentValues.Add(paramValue8);
            paramFields.Add(paramField8);

            ParameterField paramField9 = new ParameterField();
            ParameterDiscreteValue paramValue9 = new ParameterDiscreteValue();

            paramField9.Name = "cijena";
            paramValue9.Value = decimal.Parse(txtIznos.Text);
            paramField9.CurrentValues.Add(paramValue9);
            paramFields.Add(paramField9);

            ParameterField paramField10 = new ParameterField();
            ParameterDiscreteValue paramValue10 = new ParameterDiscreteValue();

            paramField10.Name = "popust";
            paramValue10.Value = decimal.Parse(txtRabat.Text);
            paramField10.CurrentValues.Add(paramValue10);
            paramFields.Add(paramField10);

            ParameterField paramField14 = new ParameterField();
            ParameterDiscreteValue paramValue14 = new ParameterDiscreteValue();

            paramField14.Name = "datum";
            paramValue14.Value = dtpDatum.Value;
            paramField14.CurrentValues.Add(paramValue14);
            paramFields.Add(paramField14);

            if (rbReklamirani.Checked == true)
            {
                path = @direktoriji + @"\Reklamirani\";
                int broj = int.Parse(txtBrojReklamiranog.Text.Trim());
                FiskalniEPSON.Properties.Settings.Default.BrojReklamirani = broj;
                FiskalniEPSON.Properties.Settings.Default.Save();

                ParameterField paramField11 = new ParameterField();
                ParameterDiscreteValue paramValue11 = new ParameterDiscreteValue();

                paramField11.Name = "brojFiskalnogRacuna";
                paramValue11.Value = "Broj reklamiranog računa:";
                paramField11.CurrentValues.Add(paramValue11);
                paramFields.Add(paramField11);

                ParameterField paramField12 = new ParameterField();
                ParameterDiscreteValue paramValue12 = new ParameterDiscreteValue();

                paramField12.Name = "fiskalniBroj";
                paramValue12.Value = txtBrojReklamiranog.Text;
                paramField12.CurrentValues.Add(paramValue12);
                paramFields.Add(paramField12);
            }
            if (rbPonuda.Checked == true)
            {
                path = @direktoriji + @"\Ponude\";
                reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ponuda.rpt");
            }

            cryRpt.Load(reportPath);
            frmPreview reportForm = new frmPreview();
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            reportForm.ShowReport(reportPath, paramFields, path + txtNazivFisk.Text + ".pdf");
            reportForm.Show();
            if (rbPonuda.Checked == true)
            {
                int broj = int.Parse(txtBrojRacuna.Text.Trim());
                broj++;
                txtBrojRacuna.Text = broj.ToString();
                FiskalniEPSON.Properties.Settings.Default.BrojPonude = broj;
                FiskalniEPSON.Properties.Settings.Default.Save();
            }
        }

        private void rbPonuda_CheckedChanged(object sender, EventArgs e)
        {
            txtNazivFisk.Text = FiskalniEPSON.Properties.Settings.Default.BrojPonude + "-" + year;
            txtBrojRacuna.Text = FiskalniEPSON.Properties.Settings.Default.BrojPonude.ToString();
            btnFiskalizuj.Enabled = false;
            rbFiskalni.Checked = true;
        }

        private void rbRacun_CheckedChanged(object sender, EventArgs e)
        {
            txtNazivFisk.Text = FiskalniEPSON.Properties.Settings.Default.BrojRacuna + "-" + year;
            txtBrojRacuna.Text = FiskalniEPSON.Properties.Settings.Default.BrojRacuna.ToString();
            btnFiskalizuj.Enabled = true;
        }

        private void rbReklamirani_CheckedChanged(object sender, EventArgs e)
        {
            btnFiskalizuj.Enabled = true;
            rbRacun.Checked = true;
        }

        private void rbFiskalni_CheckedChanged(object sender, EventArgs e)
        {
            txtNazivFisk.Text = FiskalniEPSON.Properties.Settings.Default.BrojRacuna + "-" + year;
            txtBrojRacuna.Text = FiskalniEPSON.Properties.Settings.Default.BrojRacuna.ToString();
            btnFiskalizuj.Enabled = true;
        }

        private void txtBrojRacuna_TextChanged(object sender, EventArgs e)
        {
            txtNazivFisk.Text = txtBrojRacuna.Text + "-" + year;
        }

        private List<Kupac> ucitajCSV(string putanja)
        {
            List<Kupac> podaci = new List<Kupac>();
            foreach (var linija in File.ReadLines(putanja))
            {
                var delovi = linija.Split(';');
                if (delovi.Length > 4) // Provjerava da li je linija validna
                {
                    podaci.Add(new Kupac
                    {
                        Naziv = delovi[0],
                        Grad = delovi[1],
                        Adresa = delovi[2],
                        Zip = delovi[3],
                        IdBroj = delovi[4],
                        Cijena = delovi[5]
                    });
                }
            }
            return podaci;
        }

        private void cbKupac_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbKupac.SelectedItem != null)
            {
                Kupac odabraniPodatak = (Kupac)cbKupac.SelectedItem;
                txtNazivKupca.Text = odabraniPodatak.Naziv;
                txtGrad.Text = odabraniPodatak.Grad;
                txtAdresa.Text = odabraniPodatak.Adresa;
                txtPostanski.Text = odabraniPodatak.Zip;
                txtIDbroj.Text = odabraniPodatak.IdBroj;
                txtIznos.Text = odabraniPodatak.Cijena;
            }
        }

        private void txtDirektoriji_TextChanged(object sender, EventArgs e)
        {
            FiskalniEPSON.Properties.Settings.Default.Direktoriji = txtDirektoriji.Text;
            FiskalniEPSON.Properties.Settings.Default.Save();
        }

        private void btnDnevni_Click(object sender, EventArgs e)
        {
            // Upit da li ste sigurni???
            if (MessageBox.Show("Da li ste sigurni da želite printati Dnevni izvještaj?", "Dnavni izvještaj (Z)",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                string direktoriji = txtDirektoriji.Text.Trim();

                string stringFiskalniLocal = @direktoriji + @"\dnevni_" + DateTime.Now.ToString("yyyy-MM-dd") + ".eln";
                string filePathIzvrsni = @direktoriji + @"\Temp\dnevni_" + DateTime.Now.ToString("yyyy-MM-dd") + ".eln";
                
                encOutput = Encoding.BigEndianUnicode;
                SW = new StreamWriter(stringFiskalniLocal, false, encOutput);
                
                SW.WriteLine("Z,1,______,_,__;Z");
                SW.Close();

                if (File.Exists(stringFiskalniLocal))
                    File.Move(stringFiskalniLocal, filePathIzvrsni);
                
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPresjek_Click(object sender, EventArgs e)
        {
            // Upit da li ste sigurni???
            if (MessageBox.Show("Da li ste sigurni da želite printati Presjek stanja?", "Presjek stanja (X)",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                string direktoriji = txtDirektoriji.Text.Trim();

                string stringFiskalniLocal = @direktoriji + @"\presjek_" + DateTime.Now.ToString("yyyy-MM-dd") + ".eln";
                string filePathIzvrsni = @direktoriji + @"\Temp\presjek_" + DateTime.Now.ToString("yyyy-MM-dd") + ".eln";

                encOutput = Encoding.BigEndianUnicode;
                SW = new StreamWriter(stringFiskalniLocal, false, encOutput);

                SW.WriteLine("Z,1,______,_,__;X");
                SW.Close();

                if (File.Exists(stringFiskalniLocal))
                    File.Move(stringFiskalniLocal, filePathIzvrsni);

            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message);
            }
        }
    }
}

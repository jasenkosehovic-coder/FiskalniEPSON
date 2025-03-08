using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FiskalniDATECS
{
    public partial class frmMainFiskalni : Form
    {

        StreamWriter SW;
        Encoding encOutput = null;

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

            txtNaziv.Text = txtBrojRacuna.Text + "-" + DateTime.Now.Year.ToString();

            txtNazivKupca.Text = FiskalniEPSON.Properties.Settings.Default.KupacNaziv.ToString();
            txtGrad.Text = FiskalniEPSON.Properties.Settings.Default.KupacGrad.ToString();
            txtAdresa.Text = FiskalniEPSON.Properties.Settings.Default.KupacAdresa.ToString();
            txtPostanski.Text = FiskalniEPSON.Properties.Settings.Default.KupacZip.ToString();
            txtIDbroj.Text = FiskalniEPSON.Properties.Settings.Default.KupacId.ToString();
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
            if (txtIznos.Text == "" || txtBrojRacuna.Text == "" || txtNaziv.Text == "")
            {
                MessageBox.Show("Iznos ili broj računa nije unesen.", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIznos.Focus();
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;

                if (!Directory.Exists(@"c:\ELink 2.0"))
                {
                    Directory.CreateDirectory(@"c:\ELink 2.0");
                }

                if (!Directory.Exists(@"c:\ELink 2.0\Temp"))
                {
                    Directory.CreateDirectory(@"c:\ELink 2.0\Temp");
                }

                if (!Directory.Exists(@"c:\ELink 2.0\Odgovor"))
                {
                    Directory.CreateDirectory(@"c:\ELink 2.0\Odgovor");
                }
                int brojRacuna = int.Parse(txtBrojRacuna.Text.Trim());
                brojRacuna++;
                string stringFiskalniLocal = @"c:\ELink 2.0\racun_" + brojRacuna + ".eln";
                string filePathIzvrsni = @"c:\ELink 2.0\Temp\racun_" + brojRacuna + ".eln";
                string filePathOdgovor = @"c:\ELink 2.0\Odgovor\racun_" + brojRacuna + ".eln";

                encOutput = Encoding.BigEndianUnicode;
                SW = new StreamWriter(stringFiskalniLocal, false, encOutput);

                //dodavanje footera
                SW.WriteLine("J,1,______,_,__;Operater: " + "Admin" + ";Broj Racuna: " + brojRacuna + "-" + DateTime.Now.Year.ToString() + ";Kasa: " + "1" + ";HVALA;");
                //otvaranje računa
                if (rbFiskalni.Checked == true)
                {
                    SW.WriteLine("N,1,______,_,__;");
                }
                else
                {
                    SW.WriteLine("K,1,______,_,__;" + txtBrojReklamiranog.Text.Trim() + ";");
                }

                decimal MPCzaok = decimal.Parse(txtIznos.Text.Trim());
                decimal kol = decimal.Parse(txtKolicina.Text.Trim());
                decimal popust = decimal.Parse(txtRabat.Text.Trim());
                string stopaPdv = "E";

                if (popust > 0)
                {
                    SW.WriteLine("S,1,______,_,__;+;" + brojRacuna + "-" + DateTime.Now.Year.ToString() + ";" + MPCzaok.ToString().Replace(",", ".") + ";" + String.Format("{0:0.000}", kol).Replace(",", ".") + ";" + stopaPdv + ";0;" + brojRacuna + ";-" + popust.ToString().Replace(",", ".") + ";");
                }
                else
                {
                    SW.WriteLine("S,1,______,_,__;+;" + brojRacuna + "-" + DateTime.Now.Year.ToString() + ";" + MPCzaok.ToString().Replace(",", ".") + ";" + String.Format("{0:0.000}", kol).Replace(",", ".") + ";" + stopaPdv + ";0;" + brojRacuna + ";;");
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
                SW.WriteLine("O,1,______,_,__;");
                SW.Close();

                if (File.Exists(stringFiskalniLocal))
                {
                    File.Move(stringFiskalniLocal, filePathIzvrsni);
                    System.Threading.Thread.Sleep(3000);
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
                        FiskalniEPSON.Properties.Settings.Default.BrojRacuna = brojRacuna;
                        FiskalniEPSON.Properties.Settings.Default.BrojFiskalni = brojFisk;
                        FiskalniEPSON.Properties.Settings.Default.Save();
                        MessageBox.Show("Fiskalni račun: " + brojFisk, "Uspješno!!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (lastLine.Contains("RF:"))
                    {
                        int brojFisk = 0;
                        string[] fiskBroj = lastLine.Split(':');
                        int.TryParse(fiskBroj[1], out brojFisk);
                        file.Close();
                        FiskalniEPSON.Properties.Settings.Default.BrojReklamirani = brojFisk;
                        FiskalniEPSON.Properties.Settings.Default.Save();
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
            if (rbReklamirani.Checked == true)
            {
            }
            else if (rbPonuda.Checked == true)
            {
            }
            else
            {
            }
        }

        private void rbPonuda_CheckedChanged(object sender, EventArgs e)
        {
            txtNaziv.Text = FiskalniEPSON.Properties.Settings.Default.BrojPonude + "-" + DateTime.Now.Year.ToString();
            txtBrojRacuna.Text = FiskalniEPSON.Properties.Settings.Default.BrojPonude.ToString();
        }

        private void rbRacun_CheckedChanged(object sender, EventArgs e)
        {
            txtNaziv.Text = FiskalniEPSON.Properties.Settings.Default.BrojRacuna + "-" + DateTime.Now.Year.ToString();
            txtBrojRacuna.Text = FiskalniEPSON.Properties.Settings.Default.BrojRacuna.ToString();
        }

        private void rbReklamirani_CheckedChanged(object sender, EventArgs e)
        {
            txtNaziv.Text = FiskalniEPSON.Properties.Settings.Default.BrojReklamirani + "-" + DateTime.Now.Year.ToString();
            txtBrojRacuna.Text = FiskalniEPSON.Properties.Settings.Default.BrojReklamirani.ToString();
        }

        private void rbFiskalni_CheckedChanged(object sender, EventArgs e)
        {
            txtNaziv.Text = FiskalniEPSON.Properties.Settings.Default.BrojRacuna + "-" + DateTime.Now.Year.ToString();
            txtBrojRacuna.Text = FiskalniEPSON.Properties.Settings.Default.BrojRacuna.ToString();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using Tring.Fiscal.Driver;

namespace FiskalniDATECS
{
    public partial class frmMainFiskalni : Form
    {

        StreamWriter SW;
        public frmMainFiskalni()
        {
            InitializeComponent();
        }

        private void frmMainFiskalni_Load(object sender, EventArgs e)
        {
            txtIznos.Select();
        }

        private void btnCancle_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnFiskalizuj_Click(object sender, EventArgs e)
        {
            if (txtIznos.Text == "" || txtBrojRacuna.Text == "")
            {
                MessageBox.Show("Iznos ili broj računa nije unesen.", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIznos.Focus();
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;

                SW = File.CreateText(@"c:\POS\racun.txt");

                // DODAVANJE I UPDATE CIJENE U POS PRINTER
                //                 dupliciranje; porezna stopa; šifra; cijena; naziv artikla;
                if (rbPdvE.Checked == true)
                    SW.WriteLine("107,1,______,_,__;2;2;" + txtPLU.Text.Trim() + ";" + txtIznos.Text.ToString().Replace(",", ".") + ";" + txtNaziv.Text.Trim() + ";");
                else if (rbPdvK.Checked == true)
                    SW.WriteLine("107,1,______,_,__;2;4;" + txtPLU.Text.Trim() + ";" + txtIznos.Text.ToString().Replace(",", ".") + ";" + txtNaziv.Text.Trim() + ";");

                // izmjena cijene robe                šifra;             MPC;
                SW.WriteLine("107,1,______,_,__;4;" + txtPLU.Text.Trim() + ";" + txtIznos.Text.ToString().Replace(",", ".") + ";");

                //dodavanje footera
                SW.WriteLine("350,1,______,_,__;f1,111111,Operater 1;");
                SW.WriteLine("350,1,______,_,__;+6" + txtNapomena.Text.Trim() + ": " + txtBrojRacuna.Text.Trim() + ";");
                SW.WriteLine("350,1,______,_,__;+7Kasa: 1;");
                SW.WriteLine("350,1,______,_,__;+8  HVALA NA POSJETI  ;");

                //otvaranje računa
                if (rbFiskalni.Checked == true)
                    SW.WriteLine("48,1,______,_,__;1000000000000062;1;111111;1;;");
                else
                    SW.WriteLine("48,1,______,_,__;1000000000000062;1;111111;1;" + txtBrojReklamiranog.Text.Trim() + ";");
                
                //dodavanje stavke
                SW.WriteLine("52,1,______,_,__;" + txtPLU.Text.Trim() + ";1.00;" + txtRabat.Text.Trim().Replace(",", ".") + ";");
                //subtotal na displey
                SW.WriteLine("51,1,______,_,__;");

                if (rbGotovina.Checked == true)
                {
                    SW.WriteLine("53,1,______,_,__;0;" + txtIznos.Text.ToString().Replace(",", ".") + ";");
                    SW.WriteLine("53,1,______,_,__;;;");
                }
                if (rbKartica.Checked == true)
                {
                    SW.WriteLine("53,1,______,_,__;1;" + txtIznos.Text.ToString().Replace(",", ".") + ";");
                    SW.WriteLine("53,1,______,_,__;;;");
                }
                if (rbVirman.Checked == true)
                {
                    SW.WriteLine("53,1,______,_,__;3;" + txtIznos.Text.ToString().Replace(",", ".") + ";");
                    SW.WriteLine("53,1,______,_,__;;;");
                }
                if (rbCek.Checked == true)
                {
                    SW.WriteLine("53,1,______,_,__;2;" + txtIznos.Text.ToString().Replace(",", ".") + ";");
                    SW.WriteLine("53,1,______,_,__;;;");
                }

                if (rbImaKupac.Checked == true)
                {
                    Tring.Fiscal.Driver.Kupac kup = new Tring.Fiscal.Driver.Kupac();

                    if (txtNazivKupca.Text == "" || txtGrad.Text == "" || txtAdresa.Text == "" || txtPDVbroj.Text == "" || txtPostanski.Text == "" || txtIDbroj.Text == "")
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("Niste upisali sve podatke!!!", "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNaziv.Focus();
                        SW.Close();
                        return;
                    }

                    decimal provjera = 0;
                    if (!decimal.TryParse(txtPDVbroj.Text, out provjera))
                    {
                        this.Cursor = Cursors.Default;
                        MessageBox.Show("PDV broj nije ispravno unesen", "Graška!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPDVbroj.Focus();
                        SW.Close();
                        return;
                    }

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

                    kup.Naziv = txtNazivKupca.Text.Trim();
                    kup.Grad = txtGrad.Text.Trim();
                    kup.Adresa = txtAdresa.Text.Trim();
                    kup.PDVbroj = txtPDVbroj.Text.Trim();
                    int postanski;
                    int.TryParse(txtPostanski.Text.Trim(), out postanski);
                    kup.PostanskiBroj = postanski;
                    double idBroj;
                    double.TryParse(txtIDbroj.Text.Trim(), out idBroj);
                    kup.IDbroj = idBroj;

                    SW.WriteLine("55,1,______,_,__;" + kup.IDbroj.ToString() + ";" + kup.Naziv + ";" + kup.Grad + ";" + kup.PostanskiBroj.ToString() + ";" + kup.Adresa + ";" + kup.PDVbroj + ";;");
                }

                //zatvaranje računa
                SW.WriteLine("56,1,______,_,__;");
                //otvaranje ladice za novac
                SW.WriteLine("106,1,______,_,__;");

                SW.Close();

                System.Diagnostics.Process.Start(@"c:\POS\invisible.vbs");
                System.Threading.Thread.Sleep(4000);
                this.Cursor = Cursors.Default;
                this.Close();
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message);
                return;
            }            
        }
    }
}

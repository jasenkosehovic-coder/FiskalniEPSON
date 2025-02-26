namespace FiskalniDATECS
{
    partial class frmMainFiskalni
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
            this.gbArtikal = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbPdvK = new System.Windows.Forms.RadioButton();
            this.rbPdvE = new System.Windows.Forms.RadioButton();
            this.txtNapomena = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtBrojRacuna = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtKolicina = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtIznos = new System.Windows.Forms.TextBox();
            this.txtPLU = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRabat = new System.Windows.Forms.TextBox();
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMjera = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.gbKupac = new System.Windows.Forms.GroupBox();
            this.rbNemaKupac = new System.Windows.Forms.RadioButton();
            this.rbImaKupac = new System.Windows.Forms.RadioButton();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtIDbroj = new System.Windows.Forms.TextBox();
            this.txtPDVbroj = new System.Windows.Forms.TextBox();
            this.txtPostanski = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtAdresa = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtGrad = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtNazivKupca = new System.Windows.Forms.TextBox();
            this.gbNacinPlacanja = new System.Windows.Forms.GroupBox();
            this.rbGotovina = new System.Windows.Forms.RadioButton();
            this.rbCek = new System.Windows.Forms.RadioButton();
            this.rbKartica = new System.Windows.Forms.RadioButton();
            this.rbVirman = new System.Windows.Forms.RadioButton();
            this.gbVrstaRacuna = new System.Windows.Forms.GroupBox();
            this.txtBrojReklamiranog = new System.Windows.Forms.TextBox();
            this.rbReklamirani = new System.Windows.Forms.RadioButton();
            this.rbFiskalni = new System.Windows.Forms.RadioButton();
            this.btnCancle = new System.Windows.Forms.Button();
            this.btnFiskalizuj = new System.Windows.Forms.Button();
            this.gbArtikal.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.gbKupac.SuspendLayout();
            this.gbNacinPlacanja.SuspendLayout();
            this.gbVrstaRacuna.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbArtikal
            // 
            this.gbArtikal.Controls.Add(this.groupBox1);
            this.gbArtikal.Controls.Add(this.txtNapomena);
            this.gbArtikal.Controls.Add(this.label14);
            this.gbArtikal.Controls.Add(this.txtBrojRacuna);
            this.gbArtikal.Controls.Add(this.label7);
            this.gbArtikal.Controls.Add(this.txtKolicina);
            this.gbArtikal.Controls.Add(this.label1);
            this.gbArtikal.Controls.Add(this.txtIznos);
            this.gbArtikal.Controls.Add(this.txtPLU);
            this.gbArtikal.Controls.Add(this.label6);
            this.gbArtikal.Controls.Add(this.label2);
            this.gbArtikal.Controls.Add(this.txtRabat);
            this.gbArtikal.Controls.Add(this.txtNaziv);
            this.gbArtikal.Controls.Add(this.label5);
            this.gbArtikal.Controls.Add(this.label3);
            this.gbArtikal.Controls.Add(this.txtMjera);
            this.gbArtikal.Controls.Add(this.label4);
            this.gbArtikal.Location = new System.Drawing.Point(12, 12);
            this.gbArtikal.Name = "gbArtikal";
            this.gbArtikal.Size = new System.Drawing.Size(362, 262);
            this.gbArtikal.TabIndex = 24;
            this.gbArtikal.TabStop = false;
            this.gbArtikal.Text = "Artikal";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbPdvK);
            this.groupBox1.Controls.Add(this.rbPdvE);
            this.groupBox1.Location = new System.Drawing.Point(241, 176);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(115, 80);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Stopa PDVa";
            // 
            // rbPdvK
            // 
            this.rbPdvK.AutoSize = true;
            this.rbPdvK.Location = new System.Drawing.Point(7, 47);
            this.rbPdvK.Name = "rbPdvK";
            this.rbPdvK.Size = new System.Drawing.Size(80, 20);
            this.rbPdvK.TabIndex = 19;
            this.rbPdvK.Text = "Stopa K";
            this.rbPdvK.UseVisualStyleBackColor = true;
            // 
            // rbPdvE
            // 
            this.rbPdvE.AutoSize = true;
            this.rbPdvE.Checked = true;
            this.rbPdvE.Location = new System.Drawing.Point(6, 21);
            this.rbPdvE.Name = "rbPdvE";
            this.rbPdvE.Size = new System.Drawing.Size(81, 20);
            this.rbPdvE.TabIndex = 18;
            this.rbPdvE.TabStop = true;
            this.rbPdvE.Text = "Stopa E";
            this.rbPdvE.UseVisualStyleBackColor = true;
            // 
            // txtNapomena
            // 
            this.txtNapomena.Location = new System.Drawing.Point(128, 86);
            this.txtNapomena.Name = "txtNapomena";
            this.txtNapomena.Size = new System.Drawing.Size(204, 22);
            this.txtNapomena.TabIndex = 17;
            this.txtNapomena.Text = "Broj Računa-fakture";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(30, 89);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(92, 16);
            this.label14.TabIndex = 16;
            this.label14.Text = "Napomena: ";
            // 
            // txtBrojRacuna
            // 
            this.txtBrojRacuna.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtBrojRacuna.Location = new System.Drawing.Point(128, 230);
            this.txtBrojRacuna.Name = "txtBrojRacuna";
            this.txtBrojRacuna.Size = new System.Drawing.Size(72, 22);
            this.txtBrojRacuna.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(27, 233);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(95, 16);
            this.label7.TabIndex = 14;
            this.label7.Text = "Broj računa: ";
            // 
            // txtKolicina
            // 
            this.txtKolicina.Location = new System.Drawing.Point(128, 146);
            this.txtKolicina.Name = "txtKolicina";
            this.txtKolicina.Size = new System.Drawing.Size(72, 22);
            this.txtKolicina.TabIndex = 9;
            this.txtKolicina.Text = "1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "PLU artikla: ";
            // 
            // txtIznos
            // 
            this.txtIznos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtIznos.Location = new System.Drawing.Point(128, 202);
            this.txtIznos.Name = "txtIznos";
            this.txtIznos.Size = new System.Drawing.Size(72, 22);
            this.txtIznos.TabIndex = 13;
            // 
            // txtPLU
            // 
            this.txtPLU.Location = new System.Drawing.Point(128, 30);
            this.txtPLU.MaxLength = 6;
            this.txtPLU.Name = "txtPLU";
            this.txtPLU.Size = new System.Drawing.Size(72, 22);
            this.txtPLU.TabIndex = 3;
            this.txtPLU.Text = "70000";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(70, 205);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 16);
            this.label6.TabIndex = 12;
            this.label6.Text = "Iznos: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Naziv artikla: ";
            // 
            // txtRabat
            // 
            this.txtRabat.Location = new System.Drawing.Point(128, 174);
            this.txtRabat.Name = "txtRabat";
            this.txtRabat.Size = new System.Drawing.Size(72, 22);
            this.txtRabat.TabIndex = 11;
            this.txtRabat.Text = "0,00";
            // 
            // txtNaziv
            // 
            this.txtNaziv.Location = new System.Drawing.Point(128, 58);
            this.txtNaziv.MaxLength = 32;
            this.txtNaziv.Name = "txtNaziv";
            this.txtNaziv.Size = new System.Drawing.Size(204, 22);
            this.txtNaziv.TabIndex = 5;
            this.txtNaziv.Text = "Zakupnina";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(64, 177);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Rabat: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(67, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Mjera: ";
            // 
            // txtMjera
            // 
            this.txtMjera.Location = new System.Drawing.Point(128, 118);
            this.txtMjera.Name = "txtMjera";
            this.txtMjera.Size = new System.Drawing.Size(72, 22);
            this.txtMjera.TabIndex = 7;
            this.txtMjera.Text = "KOM";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(51, 149);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Količina: ";
            // 
            // gbKupac
            // 
            this.gbKupac.Controls.Add(this.rbNemaKupac);
            this.gbKupac.Controls.Add(this.rbImaKupac);
            this.gbKupac.Controls.Add(this.label8);
            this.gbKupac.Controls.Add(this.label9);
            this.gbKupac.Controls.Add(this.label10);
            this.gbKupac.Controls.Add(this.txtIDbroj);
            this.gbKupac.Controls.Add(this.txtPDVbroj);
            this.gbKupac.Controls.Add(this.txtPostanski);
            this.gbKupac.Controls.Add(this.label11);
            this.gbKupac.Controls.Add(this.txtAdresa);
            this.gbKupac.Controls.Add(this.label12);
            this.gbKupac.Controls.Add(this.txtGrad);
            this.gbKupac.Controls.Add(this.label13);
            this.gbKupac.Controls.Add(this.txtNazivKupca);
            this.gbKupac.Location = new System.Drawing.Point(380, 12);
            this.gbKupac.Name = "gbKupac";
            this.gbKupac.Size = new System.Drawing.Size(319, 237);
            this.gbKupac.TabIndex = 25;
            this.gbKupac.TabStop = false;
            this.gbKupac.Text = "Komitent";
            // 
            // rbNemaKupac
            // 
            this.rbNemaKupac.AutoSize = true;
            this.rbNemaKupac.Location = new System.Drawing.Point(135, 29);
            this.rbNemaKupac.Name = "rbNemaKupac";
            this.rbNemaKupac.Size = new System.Drawing.Size(113, 20);
            this.rbNemaKupac.TabIndex = 9;
            this.rbNemaKupac.Text = "Nema kupac";
            this.rbNemaKupac.UseVisualStyleBackColor = true;
            // 
            // rbImaKupac
            // 
            this.rbImaKupac.AutoSize = true;
            this.rbImaKupac.Checked = true;
            this.rbImaKupac.Location = new System.Drawing.Point(22, 29);
            this.rbImaKupac.Name = "rbImaKupac";
            this.rbImaKupac.Size = new System.Drawing.Size(97, 20);
            this.rbImaKupac.TabIndex = 8;
            this.rbImaKupac.TabStop = true;
            this.rbImaKupac.Text = "Ima kupac";
            this.rbImaKupac.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(51, 208);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(59, 16);
            this.label8.TabIndex = 6;
            this.label8.Text = "ID Broj:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(2, 152);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(112, 16);
            this.label9.TabIndex = 3;
            this.label9.Text = "Poštanski Broj:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(38, 180);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(75, 16);
            this.label10.TabIndex = 5;
            this.label10.Text = "PDV Broj:";
            // 
            // txtIDbroj
            // 
            this.txtIDbroj.Location = new System.Drawing.Point(120, 205);
            this.txtIDbroj.MaxLength = 13;
            this.txtIDbroj.Name = "txtIDbroj";
            this.txtIDbroj.Size = new System.Drawing.Size(115, 22);
            this.txtIDbroj.TabIndex = 7;
            // 
            // txtPDVbroj
            // 
            this.txtPDVbroj.Location = new System.Drawing.Point(120, 177);
            this.txtPDVbroj.MaxLength = 12;
            this.txtPDVbroj.Name = "txtPDVbroj";
            this.txtPDVbroj.Size = new System.Drawing.Size(115, 22);
            this.txtPDVbroj.TabIndex = 6;
            // 
            // txtPostanski
            // 
            this.txtPostanski.Location = new System.Drawing.Point(118, 149);
            this.txtPostanski.MaxLength = 5;
            this.txtPostanski.Name = "txtPostanski";
            this.txtPostanski.Size = new System.Drawing.Size(117, 22);
            this.txtPostanski.TabIndex = 5;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(49, 124);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(62, 16);
            this.label11.TabIndex = 2;
            this.label11.Text = "Adresa:";
            // 
            // txtAdresa
            // 
            this.txtAdresa.Location = new System.Drawing.Point(118, 121);
            this.txtAdresa.MaxLength = 32;
            this.txtAdresa.Name = "txtAdresa";
            this.txtAdresa.Size = new System.Drawing.Size(190, 22);
            this.txtAdresa.TabIndex = 4;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(65, 96);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(46, 16);
            this.label12.TabIndex = 1;
            this.label12.Text = "Grad:";
            // 
            // txtGrad
            // 
            this.txtGrad.Location = new System.Drawing.Point(117, 93);
            this.txtGrad.MaxLength = 26;
            this.txtGrad.Name = "txtGrad";
            this.txtGrad.Size = new System.Drawing.Size(191, 22);
            this.txtGrad.TabIndex = 3;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(59, 64);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(51, 16);
            this.label13.TabIndex = 0;
            this.label13.Text = "Naziv:";
            // 
            // txtNazivKupca
            // 
            this.txtNazivKupca.Location = new System.Drawing.Point(117, 61);
            this.txtNazivKupca.MaxLength = 32;
            this.txtNazivKupca.Name = "txtNazivKupca";
            this.txtNazivKupca.Size = new System.Drawing.Size(191, 22);
            this.txtNazivKupca.TabIndex = 2;
            // 
            // gbNacinPlacanja
            // 
            this.gbNacinPlacanja.Controls.Add(this.rbGotovina);
            this.gbNacinPlacanja.Controls.Add(this.rbCek);
            this.gbNacinPlacanja.Controls.Add(this.rbKartica);
            this.gbNacinPlacanja.Controls.Add(this.rbVirman);
            this.gbNacinPlacanja.Location = new System.Drawing.Point(385, 255);
            this.gbNacinPlacanja.Name = "gbNacinPlacanja";
            this.gbNacinPlacanja.Size = new System.Drawing.Size(314, 93);
            this.gbNacinPlacanja.TabIndex = 26;
            this.gbNacinPlacanja.TabStop = false;
            this.gbNacinPlacanja.Text = "Način plačanja";
            // 
            // rbGotovina
            // 
            this.rbGotovina.AutoSize = true;
            this.rbGotovina.Checked = true;
            this.rbGotovina.Location = new System.Drawing.Point(43, 31);
            this.rbGotovina.Name = "rbGotovina";
            this.rbGotovina.Size = new System.Drawing.Size(88, 20);
            this.rbGotovina.TabIndex = 18;
            this.rbGotovina.TabStop = true;
            this.rbGotovina.Text = "Gotovina";
            this.rbGotovina.UseVisualStyleBackColor = true;
            // 
            // rbCek
            // 
            this.rbCek.AutoSize = true;
            this.rbCek.Location = new System.Drawing.Point(201, 57);
            this.rbCek.Name = "rbCek";
            this.rbCek.Size = new System.Drawing.Size(53, 20);
            this.rbCek.TabIndex = 21;
            this.rbCek.Text = "Ček";
            this.rbCek.UseVisualStyleBackColor = true;
            // 
            // rbKartica
            // 
            this.rbKartica.AutoSize = true;
            this.rbKartica.Location = new System.Drawing.Point(43, 59);
            this.rbKartica.Name = "rbKartica";
            this.rbKartica.Size = new System.Drawing.Size(74, 20);
            this.rbKartica.TabIndex = 19;
            this.rbKartica.Text = "Kartice";
            this.rbKartica.UseVisualStyleBackColor = true;
            // 
            // rbVirman
            // 
            this.rbVirman.AutoSize = true;
            this.rbVirman.Location = new System.Drawing.Point(201, 31);
            this.rbVirman.Name = "rbVirman";
            this.rbVirman.Size = new System.Drawing.Size(74, 20);
            this.rbVirman.TabIndex = 20;
            this.rbVirman.Text = "Virman";
            this.rbVirman.UseVisualStyleBackColor = true;
            // 
            // gbVrstaRacuna
            // 
            this.gbVrstaRacuna.Controls.Add(this.txtBrojReklamiranog);
            this.gbVrstaRacuna.Controls.Add(this.rbReklamirani);
            this.gbVrstaRacuna.Controls.Add(this.rbFiskalni);
            this.gbVrstaRacuna.Location = new System.Drawing.Point(12, 280);
            this.gbVrstaRacuna.Name = "gbVrstaRacuna";
            this.gbVrstaRacuna.Size = new System.Drawing.Size(362, 68);
            this.gbVrstaRacuna.TabIndex = 27;
            this.gbVrstaRacuna.TabStop = false;
            this.gbVrstaRacuna.Text = "Vrsta računa";
            // 
            // txtBrojReklamiranog
            // 
            this.txtBrojReklamiranog.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtBrojReklamiranog.ForeColor = System.Drawing.Color.Red;
            this.txtBrojReklamiranog.Location = new System.Drawing.Point(263, 27);
            this.txtBrojReklamiranog.MaxLength = 5;
            this.txtBrojReklamiranog.Name = "txtBrojReklamiranog";
            this.txtBrojReklamiranog.Size = new System.Drawing.Size(69, 26);
            this.txtBrojReklamiranog.TabIndex = 62;
            // 
            // rbReklamirani
            // 
            this.rbReklamirani.AutoSize = true;
            this.rbReklamirani.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.rbReklamirani.Location = new System.Drawing.Point(144, 32);
            this.rbReklamirani.Name = "rbReklamirani";
            this.rbReklamirani.Size = new System.Drawing.Size(113, 20);
            this.rbReklamirani.TabIndex = 61;
            this.rbReklamirani.Text = "Reklamirani:";
            this.rbReklamirani.UseVisualStyleBackColor = true;
            // 
            // rbFiskalni
            // 
            this.rbFiskalni.AutoSize = true;
            this.rbFiskalni.Checked = true;
            this.rbFiskalni.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.rbFiskalni.Location = new System.Drawing.Point(30, 33);
            this.rbFiskalni.Name = "rbFiskalni";
            this.rbFiskalni.Size = new System.Drawing.Size(80, 20);
            this.rbFiskalni.TabIndex = 60;
            this.rbFiskalni.TabStop = true;
            this.rbFiskalni.Text = "Fiskalni";
            this.rbFiskalni.UseVisualStyleBackColor = true;
            // 
            // btnCancle
            // 
            this.btnCancle.Location = new System.Drawing.Point(569, 354);
            this.btnCancle.Name = "btnCancle";
            this.btnCancle.Size = new System.Drawing.Size(130, 46);
            this.btnCancle.TabIndex = 29;
            this.btnCancle.Text = "Izlaz";
            this.btnCancle.UseVisualStyleBackColor = true;
            this.btnCancle.Click += new System.EventHandler(this.btnCancle_Click);
            // 
            // btnFiskalizuj
            // 
            this.btnFiskalizuj.Location = new System.Drawing.Point(12, 354);
            this.btnFiskalizuj.Name = "btnFiskalizuj";
            this.btnFiskalizuj.Size = new System.Drawing.Size(130, 46);
            this.btnFiskalizuj.TabIndex = 28;
            this.btnFiskalizuj.Text = "OK";
            this.btnFiskalizuj.UseVisualStyleBackColor = true;
            this.btnFiskalizuj.Click += new System.EventHandler(this.btnFiskalizuj_Click);
            // 
            // frmMainFiskalni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(713, 414);
            this.Controls.Add(this.btnCancle);
            this.Controls.Add(this.btnFiskalizuj);
            this.Controls.Add(this.gbVrstaRacuna);
            this.Controls.Add(this.gbNacinPlacanja);
            this.Controls.Add(this.gbKupac);
            this.Controls.Add(this.gbArtikal);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ForeColor = System.Drawing.Color.Navy;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMainFiskalni";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fiskalni";
            this.Load += new System.EventHandler(this.frmMainFiskalni_Load);
            this.gbArtikal.ResumeLayout(false);
            this.gbArtikal.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbKupac.ResumeLayout(false);
            this.gbKupac.PerformLayout();
            this.gbNacinPlacanja.ResumeLayout(false);
            this.gbNacinPlacanja.PerformLayout();
            this.gbVrstaRacuna.ResumeLayout(false);
            this.gbVrstaRacuna.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbArtikal;
        private System.Windows.Forms.TextBox txtNapomena;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtBrojRacuna;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtKolicina;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtIznos;
        private System.Windows.Forms.TextBox txtPLU;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtRabat;
        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMjera;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox gbKupac;
        private System.Windows.Forms.RadioButton rbNemaKupac;
        private System.Windows.Forms.RadioButton rbImaKupac;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtIDbroj;
        private System.Windows.Forms.TextBox txtPDVbroj;
        private System.Windows.Forms.TextBox txtPostanski;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtAdresa;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtGrad;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtNazivKupca;
        private System.Windows.Forms.GroupBox gbNacinPlacanja;
        private System.Windows.Forms.RadioButton rbGotovina;
        private System.Windows.Forms.RadioButton rbCek;
        private System.Windows.Forms.RadioButton rbKartica;
        private System.Windows.Forms.RadioButton rbVirman;
        private System.Windows.Forms.GroupBox gbVrstaRacuna;
        private System.Windows.Forms.TextBox txtBrojReklamiranog;
        private System.Windows.Forms.RadioButton rbReklamirani;
        private System.Windows.Forms.RadioButton rbFiskalni;
        private System.Windows.Forms.Button btnCancle;
        private System.Windows.Forms.Button btnFiskalizuj;
        private System.Windows.Forms.RadioButton rbPdvK;
        private System.Windows.Forms.RadioButton rbPdvE;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}


# FiskalniEPSON

Windows Forms desktop app for issuing fiscal receipts on an **EPSON fiscal printer** (Bosnia and Herzegovina) through the **ELink 2.0** file-exchange service, and for printing matching A4 invoices and offers with Crystal Reports.

The UI is in Bosnian.

## Features

- **Fiscal receipt** (`Fiskalni`): sends one line item to the fiscal printer and reads back the fiscal receipt number (`BF:`).
- **Refund receipt** (`Reklamirani`): issues a refund against an existing fiscal receipt number (`RF:`).
- **Offer** (`Ponuda`): A4 offer only, never fiscalized; has its own numbering.
- **A4 invoice / offer PDF**: rendered with Crystal Reports (`faktura.rpt`, `ponuda.rpt`), shown in a preview window and exported to PDF automatically.
- **Customer list**: customers loaded from `kupci.csv` into a dropdown; picking one fills name, city, address, ZIP, ID number and default price.
- **Daily report (Z)** and **interim report (X)** (`Dnevni izvjestaj`, `Presjek stanja`).
- VAT rates `A`, `E`, `J`, `K`; payment methods cash, card, bank transfer, cheque; quantity and discount.
- Invoice, offer, fiscal and refund counters, and the last customer, are kept between sessions in user settings.

## Requirements

- Windows
- Visual Studio 2017 or newer
- .NET Framework 4.5 / 4.5.2
- **SAP Crystal Reports runtime for Visual Studio** (version 13.0.x, the project references 13.0.3500.0)
- **ELink 2.0** fiscal service, installed and connected to the EPSON fiscal printer

The project also references `Tring.Fiscal.Driver` (expected at `C:\Program Files\Tring\TringFiscal\`) and `FlashControlV71`. Neither is used in code; remove the references if they break the build.

## Build and run

1. Open `FiskalniEPSON.sln` in Visual Studio.
2. Restore missing references (Crystal Reports) if needed.
3. Build and run (`F5`). Output is `FiskalniEPSON.exe`.

`faktura.rpt`, `ponuda.rpt` and `kupci.csv` are copied to the output folder on build; the app loads them from the folder it runs in.

## Configuration

Set **Kasa direktoriji** in the main window to the ELink working folder (default `C:\ELink 2.0`). The value is saved immediately.

The app creates these subfolders when needed:

| Folder        | Purpose                                         |
|---------------|-------------------------------------------------|
| `Temp\`       | Command files picked up by ELink                |
| `Odgovor\`    | Response files written back by ELink            |
| `Racuni\`     | PDFs of invoices                                |
| `Reklamirani\`| PDFs of refund invoices                         |
| `Ponude\`     | PDFs of offers                                  |

## How fiscalization works

1. The app writes a command file `racun_<number>.eln` (UTF-16 BE) in the ELink folder.
2. It moves the file to `Temp\`, where ELink sends it to the printer.
3. After 5 seconds it reads `Odgovor\racun_<number>.eln`:
   - `BF:<n>`: fiscal receipt number `n`, invoice counter goes up by one.
   - `RF:<n>`: refund receipt number `n`.
   - `,ER;` on a line: error in that item, shown to the user.
   - No response file: printer is probably off or ELink is not running.
4. On success the A4 invoice is generated and saved as PDF.

Command lines used:

```
N,1,______,_,__;                                   open fiscal receipt
K,1,______,_,__;<refunded no.>;                    open refund receipt
S,1,______,_,__;+;<name>;<price>;<qty>;<VAT>;0;<plu>;[-<discount>;]   sale item
T,1,______,_,__;<payment>;[<ID>;<name>;<address>;<zip>;<city>;]      total and close
Z,1,______,_,__;Z                                  daily report
Z,1,______,_,__;X                                  interim report
```

Payment codes: `P` cash, `D` card, `V` bank transfer, `C` cheque.

## Customer file (`kupci.csv`)

Semicolon-separated, no header, one customer per line:

```
Name;City;Address;ZIP;ID number;Price
Example d.o.o.;Sarajevo;Example street 1;71000;4200000000000;100,00
```

The price column may be empty (keep the trailing `;`). The ID number must have 13 digits when the receipt includes a customer.

## Project layout

```
FiskalniEPSON.sln
FiskalniDATECS/
  Program.cs          entry point
  frmMain.cs          main form: fiscalization, reports, customer list
  frmPreview.cs       Crystal Reports preview and PDF export
  Kupac.cs            customer model
  faktura.rpt         A4 invoice report
  ponuda.rpt          A4 offer report
  kupci.csv           customer list
  app.config          user settings (counters, last customer, ELink folder)
```

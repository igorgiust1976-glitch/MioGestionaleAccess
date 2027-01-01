# Pacchetto di installazione (Gestionale Sagre)

Questa cartella contiene lo script Inno Setup per generare un installer Windows (`setup.exe`)
autonomo, che non richiede di avere .NET installato sul PC di destinazione.

## Come rigenerare l'installer dopo una modifica al codice

1. Pubblicare l'applicazione in modalità self-contained (dalla cartella principale del progetto):

   ```powershell
   dotnet publish MioGestionaleAccess.csproj -c Release -r win-x64 --self-contained true -o publish\win-x64
   ```

2. Compilare lo script Inno Setup (richiede [Inno Setup 6](https://jrsoftware.org/isinfo.php) installato):

   ```powershell
   & "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe" installer\GestionaleSagre.iss
   ```

3. Il setup generato si trova in `installer\output\GestionaleSagre_Setup_x64.exe`.

La cartella `publish\` e `installer\output\` sono escluse da Git (sono artefatti di build, non codice sorgente).

## Note importanti

- **Provider Access (ACE OLEDB)**: il programma usa `Microsoft.ACE.OLEDB.12.0` per leggere il database
  Access. Questo componente **non è incluso** nell'installer. Se il PC di destinazione non ha
  Microsoft Access/Office installato, va installato separatamente il
  ["Microsoft Access Database Engine 2016 Redistributable"](https://www.microsoft.com/download/details.aspx?id=54920)
  (versione a 64 bit, coerente con l'installer che è x64). Il setup mostra un avviso automatico
  a fine installazione se il provider non risulta registrato.
- **Installazione per utente, senza privilegi di amministratore**: l'app viene installata in
  `%LOCALAPPDATA%\Programs\Gestionale Sagre`, perché il database Access vive accanto
  all'eseguibile e deve restare scrivibile durante l'uso quotidiano.
- **Aggiornamenti**: se si reinstalla l'app su un PC dove è già presente un database con dati reali,
  il file `Sagre_0.001.accdb` incluso nel pacchetto **non sovrascrive** quello esistente
  (viene copiato solo se manca).

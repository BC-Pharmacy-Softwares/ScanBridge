# ScanBridge

ScanBridge is a standalone Windows desktop app for previewing scanned prescription batches before filing them in WinRx.

Powered by [PharmAid](https://www.pharmaid.ca/). The logos and icons extracted from the supplied brand identity board are in the Assets folder.

## Run the preview app

Download the Windows x64 **Installer.exe** from [GitHub Releases](https://github.com/BC-Pharmacy-Softwares/ScanBridge/releases/latest). The installer creates a **ScanBridge** desktop shortcut and Start menu entry for your Windows account. To remove it, exit ScanBridge from its tray menu and uninstall **ScanBridge** in Windows **Installed apps**. Uninstall keeps the queue, archived originals, and settings in your local app data.

The **Portable.exe** runs directly from wherever you download it. Both builds include the .NET runtime.

Open **Audit log** on the main toolbar to see events across all batches. Search by batch number, Windows user, or event text. The selected batch also has its own **Audit history** below the preview.

In **Batch queue**, select **Needs attention** to see failed scans, batches awaiting review, and submissions that still need WinRx confirmation. The list shows the reason beside the batch number. Switch to **All batches** to see completed work.

Use **Refresh** to check Incoming immediately. After ScanBridge reads a PDF from its watched **Batch scan input folder**, it verifies the archived original and removes the matching source file from Incoming. Failed scans or files still being written stay in the folder. **In Incoming** shows the remaining file count and any matching batches. Archived originals and their audit history remain available in **All batches**. PDFs selected through **Import PDFs** stay at their original location unless that location is also the watched folder.

Closing or minimizing the main window sends ScanBridge to the Windows notification area and keeps automatic intake running. Double-click its icon or choose **Open ScanBridge** from the icon menu to reopen it. Choose **Exit ScanBridge** to stop after any active import or scan finishes.

1. Open **Settings** to choose the **Batch scan input folder** for scanner output, the **Manual review folder** for PDFs exported for staff handling, and **PDF Storage** for the WinRx PDF root (for example `D:\WinRX\pdf`). Filed PDFs are in `BatchScan\YYYY-MM` beneath that root. Select **Import PDFs**, or use **Open Incoming folder** and copy a batch PDF there. Automatic intake runs while the app is open. Use a unique filename per incoming batch. Choose **Open PDF Storage** to view the month folders.
2. Select a batch and page to preview the scan. ScanBridge reads Code 39 and Code 128 labels, checks small rotations for tilted labels, and proposes groups. Duplex pairs follow the physical scan order. The optional blank-back check excludes nearly white reverse pages from proposed documents and preserves them in the archived original. Restore a page from the review screen if needed. First/last mode expects a matching label at both ends of each group and flags questionable boundaries.
3. Review the pages, correct labels, regroup or exclude pages, and enter each proposed link as a location code and prescription number. Enter multiple links on separate lines for pages shared by prescriptions. For an odd-page duplex batch or a batch with unmatched first/last labels, rescan the complete batch or save the intended groups in **Regroup pages** before marking it reviewed.
4. Use **Export proposed PDF** to copy the selected document's original pages to the review folder. Several proposed links can refer to the same document. Mark the batch reviewed after confirming the proposed links. The queue, archived copies, review decisions, and audit history stay under `%LOCALAPPDATA%\ScanBridge`.

This build uses the desktop session for intake. ScanBridge supports direct filing for Written Rx and RCPT patient documents. The optional WinRxBatchScan handoff remains available for original scans.

### File reviewed PDFs directly in WinRx

1. Set **PDF Storage** to the PDF root WinRx reads. Under **Filing method**, choose **File directly in WinRx** and save your WinRx SQL connection. Direct filing requires access to the PDF folder and SQL permission to read the destinations and register attachment records.
2. Review the pages and correct their labels or grouping as needed. ScanBridge proposes a location and Rx number from recognized prescription barcodes. Use **Edit proposed links** to correct or supply them. Choose **Mark reviewed** to confirm the proposed Rx and RCPT patient links, then choose **File reviewed batch in WinRx**.
3. ScanBridge saves the reviewed pages under `BatchScan\YYYY-MM`, registers the relative paths in WinRx, and reads back the links and PDF bytes. Open the resulting attachment under **View Written Rx** or **Patient → Documents** to confirm it in WinRx, then choose **Confirm WinRx filing**.
4. If filing is interrupted, retry the same batch with the same SQL and storage settings. ScanBridge reuses the prepared PDF and existing matching attachment records.

**Settings → Check direct filing** checks whether PDF Storage is reachable and whether the selected SQL login has the expected attachment schema and permissions. It reads metadata without filing a document. ScanBridge verifies and saves the PDF first, fills unmapped writable text columns with empty strings, and leaves unknown numeric and date fields to their schema defaults. A required field with no known mapping stops filing before a PDF is copied into WinRx storage.

### Send a batch to live WinRx processing

1. In **Settings → Filing method**, choose **Send through WinRxBatchScan** to use the vendor handoff or **Review and export only** to keep filing off. When using the handoff, enter the **Batch Scan Input Folder** shown in WinRxBatchScan. Keep it separate from scanner input, manual review, and PDF Storage. In WinRxBatchScan, choose the mode that matches the scanner and confirm that existing attachments are handled as intended, such as by using its Append setting.
2. Import a fresh scanner PDF and review the proposed barcodes. Choose **Send to WinRxBatchScan** to submit the original PDF. If staff edited barcodes, exclusions, grouping, or links in ScanBridge, use the reviewed export for manual filing or send a fresh source PDF with the intended barcodes.
3. In WinRxBatchScan, check the processing log for the submitted filename shown in ScanBridge. For a duplex batch with an odd page count, check `OddPagesDuplexBatchFiles`. Open every expected attachment in **Patient → Documents** or **View Written Rx**, as applicable. Use **Confirm WinRx filing** to record that check in ScanBridge. If a submission is interrupted, check the vendor log before sending the PDF by any other route.

### Connect to a WinRx SQL Server

Open **Settings → WinRx SQL connection** and enter the SQL Server instance, database (defaults to `winrxdata`), and SQL login. **Test connection** opens the selected database and runs `SELECT 1`. **Save & connect** stores settings only after that check succeeds. ScanBridge retains one profile per Windows user and protects it with Windows DPAPI. SQL Server must present a trusted certificate that matches the server name.

If the certificate is trusted but uses a different DNS name, enter its name in **Certificate DNS name**. If your SQL Server uses a self-signed certificate, choose the exact public certificate provided by your SQL Server administrator in **Server certificate file**. ScanBridge checks the presented certificate against that file. Update the saved path or file when the server certificate changes.

**Trust server certificate** keeps SQL encryption enabled and skips server identity verification. It is off by default. Use it only for a WinRx server you know and trust.

**Check Rx in WinRx** uses the number inside an `R…A` barcode to count matches in `dbo.RX`. It shows the complete barcode and leaves location confirmation to staff.

Four-letter document codes followed by a ten-digit PHN, such as the configured `RCPT` format, are proposed patient document links. ScanBridge masks the PHN in the proposed document list. Staff confirm the destination before marking the preview reviewed. In **First / last labels** mode, matching `FP-` and `LP-` labels delimit a document and preserve the pages between them. Signature, narcotic, consult, and prescription-level custom document filing require their own verified WinRx operations.

### Build from source

With the .NET 10 SDK installed, run:

```powershell
dotnet publish -c Release -r win-x64 --self-contained -o artifacts/ScanBridge
```

To build Setup, publish a single-file executable and pass its absolute path to [NSIS](https://nsis.sourceforge.io/Download). Run these commands from the repository root with `makensis.exe` on your PATH.

```powershell
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:IncludeAllContentForSelfExtract=true -o artifacts/portable
makensis.exe "/DPORTABLE_EXE=$PWD\artifacts\portable\ScanBridge.exe" "/DOUTPUT_EXE=$PWD\artifacts\ScanBridge-Windows-x64-Installer.exe" installer\ScanBridge.nsi
```

## Workflow

1. A scanner saves a batch PDF to an Incoming folder. A Windows service waits for the file to finish copying, preserves the original, and records the batch in a durable local queue.
2. The processor reads Code 39 and Code 128 barcodes, groups simplex, duplex, and first-page/last-page scans, and resolves each prescription using its number and location code. A shared page can link to multiple prescriptions.
3. The processor saves the PDF and registers each verified destination. A link is complete once its attachment can be read back. Staff confirm the pilot results in WinRx under **View Written Rx**.
4. The Review screen shows unreadable barcodes, ambiguous matches, incomplete page groups, and failed writes. Staff can preview and regroup pages, correct barcodes, retry individual links, or exclude pages with a recorded reason.

## Implementation milestones

- **Prove WinRx integration.** Test prescription lookup, PDF storage, registration, and ordered retrieval with anonymized data. Check append behavior, interrupted writes, and whether verified attachments clear the expected entries in WinAudit.
- **Build preview mode.** Implement folder intake, local SQLite job tracking, PDF grouping, and barcode recognition. Show the proposed documents and prescription links without writing to WinRx.
- **Build staff review.** Add batch summaries, previews, manual corrections, per-link retries, and an audit history.
- **Enable verified filing.** Add the WinRx integration and confirm that retries avoid duplicate records while allowing distinct scans to be appended in the intended order.
- **Pilot with one scanner.** Test normal batches, duplex pairs, multipage groups, shared pages, unreadable labels, existing attachments, and outage recovery before taking ownership of the live input folder.

The OATRx Bridge is the first integration candidate. The proof of concept needs to confirm prescription linkage, PDF path handling, scan order, and recovery from a partial write before production use.

[WinRxBatchScan vendor workflow](https://helpcomputersoftware.com/winrxbatchscan.html)

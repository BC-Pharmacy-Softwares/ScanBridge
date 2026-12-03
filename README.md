# ScanBridge

ScanBridge is a planned Windows app for filing scanned prescription PDFs in WinRx. This repository is at the planning stage.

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

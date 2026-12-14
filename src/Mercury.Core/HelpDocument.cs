namespace Mercury;

public sealed class HelpSection
{
    public string Id { get; init; } = "";
    public string Title { get; init; } = "";
    public string Body { get; init; } = "";
}

public static class HelpDocument
{
    public static IReadOnlyList<HelpSection> Sections { get; } =
    [
        new()
        {
            Id = "start",
            Title = "Mercury",
            Body =
                "Mercury copies files from any Explorer path to a folder, USB, UNC share, or a Catcher over HTTPS. " +
                "Jobs can pause, resume, and verify that destination files match. There is no installer.\n\n" +
                "Data defaults to %APPDATA%\\Mercury so journals survive swapping the exe. Open Options → Settings for every file Mercury writes. " +
                "Use portable mode (beside the exe) only if you want a USB toolkit copy.\n\n" +
                "Help → How to use Mercury is searchable. Theme and Settings live under Options (not tabs). Console, History, and Network are under View. " +
                "Visible tabs: Transfer, Queue, Tree, Compare. Sections: Transfer, Job options, RoboFlags, Progress, Tree, Compare, Queue, Console, History, Network, Catcher setup, Theme, Settings."
        },
        new()
        {
            Id = "transfer",
            Title = "Transfer tab",
            Body =
                "Source and Destination accept browse, paste, or drag-drop. Destination can be a folder or Catcher (HTTPS). " +
                "Browse Source remembers the last Source folder; Browse Destination remembers the last Destination. Recents stay independent.\n\n" +
                "You can pick several source folders in one Browse dialog (same parent), then Browse again from another location — each Add/Browse appends without wiping earlier picks. The selected-folders list under Source has Remove and Clear. " +
                "Destination works the same way: Add, Browse, paste, or drop more than one folder. One destination stays the simple path. Two or more copy the same sources to each dest in one job (dest1, then dest2, …). Catcher is still a single destination. " +
                "A selected folder copies as dest\\FolderName (Explorer-style) — Include source folder name is on by default. " +
                "Packed transport zips live under that landing in a compressed work folder (dest\\Anchor Span\\compressed\\…zip), never as dest\\compressed beside Anchor Span. After unpack, dest matches the source tree under the landing and the zip is deleted. " +
                "Two sources both named Photos land as dest\\Photos and dest\\Photos (2). Multiple folders keep their names even if Include is off, so trees do not smash. " +
                "Pick the parent destination; Will land in under Destination shows every landing path before Start. " +
                "Uncheck Include only for a single source when you want contents-only (robocopy-style). " +
                "Drive roots always dump contents into dest (no extra D) unless several sources are selected (then dest\\C, dest\\D). " +
                "Browsing Destination inside a previous copy will nest FolderName again.\n\n" +
                "Start, Pause, Pause after this file, and Stop live at the bottom of the Progress header, under the file currently copying. Add to queue and Save job stay at the bottom of this tab. " +
                "Start runs the job now. If the job is paused, or Source/Dest match a stopped, incomplete, or queued job, Start relabels to Resume and continues that same job id — it does not mint a duplicate. Add to queue stores a new Pending row and does not start it. Resume last (Queue tab) continues the journal of the last job (including deferred files). " +
                "Before resume, Mercury asks whether to check the source for changes first (Yes = walk vs journal, cancellable; No = journal as-is).\n\n" +
                "Pause stops between chunks of the current file (temp .mercury.tmp stays until you Resume). Elapsed freezes and Speed shows 0 B/s while paused. " +
                "Stop or Close now also keeps .mercury.tmp for large files so Resume last continues from the last written offset instead of recopying from byte 0. " +
                "Pause after this file finishes the file in flight, then pauses — it will not cut the temp mid-stream. " +
                "The button becomes Remove Pause after while waiting; click it to cancel. " +
                "If the remaining file will take 10 seconds or more, Mercury shows that wait when you click it, and the Progress header shows a live Pause after this file: ~Xm line.\n\n" +
                "Stop cancels and keeps progress for Resume last (this is a clean stop — next launch will not prompt). " +
                "Close (X / Alt+F4) while a job is copying asks: Wait for this file, Close now, or Cancel. " +
                "Wait for this file uses Pause after this file, then exits. Close now keeps the in-flight .mercury.tmp (offset resume) and leaves a dirty heartbeat so the next launch offers resume. " +
                "A crash, kill, or reboot leaves the same dirty flag.\n\n" +
                "Stop cancels and keeps progress for Resume last. Pause all / Resume all on the Queue tab apply to every running job."
        },
        new()
        {
            Id = "options",
            Title = "Job options",
            Body =
                "Job options order: Schedule + days + Overwrite, then Window + Verify, then Unlimited / Max / Dry Run / Move / Small Files / Unpack zip / Skip Compressed / Ignore Storage Limit / RoboFlags / Retries / Wait.\n\n" +
                "Max throttles this job. The unit sits to the right of the box and follows the Global unit checkbox (1 MB/s = 8 Mbps). Stored caps stay MB/s.\n\n" +
                "Global bandwidth Min / Unlimited / Max / Throttle Active PC apply to all jobs immediately. Min, Max, and Throttle boxes share one column, then the unit. Unlimited is a checkbox with no box; Max is disabled while Unlimited is on. The unit checkbox is labeled with the unit you are not using (MB/s while the boxes show Mbps, Mbps while they show MB/s). Click it to switch those boxes and Progress Speed.\n\n" +
                "Throttle Active PC: while other programs are using the PC " +
                "(CPU above about 18%, excluding Mercury’s own copy when possible), every job is capped at that speed. " +
                "When the PC is idle, Unlimited / Max still apply. The cap takes effect mid-job — no restart.\n\n" +
                "Window pauses copying outside the daily hours (status: Paused — outside hours).\n\n" +
                "Retries / Wait: immediate retries on a locked file. If those fail with a sharing/lock error, Mercury defers the file and retries at 25%, 50%, 75%, and 100% of bytes copied (or at the end of a small job) so you can close the file.\n\n" +
                "Overwrite: skip if dest is newer or equal (2-second FAT tolerance only when RoboFlags → FAT 2s times is on), always, or never if dest exists. The combo is sized to the longest choice.\n\n" +
                "Verify Quick checks size + timestamp. Thorough also hashes (xxHash64).\n\n" +
                "Dry Run enumerates only.\n\n" +
                "Move (default off) copies and verifies as usual, then deletes each source file only after every destination in the job has verified it. Cancel, failed copy, failed verify, or Dry Run leave the source. Cross-volume is copy + delete. Source folders are left in place even if they become empty.\n\n" +
                "By default Mercury plans the job after enumerate: already-compressed and large sequential files start copying immediately while a pack worker zips small-file pockets (stored/uncompressed zip unless a sample shows deflate wins). " +
                "Small Files is an override to pack every non-compressed file into a transport zip (USB / many tiny files), then unpack a normal folder tree and delete the zip. " +
                "Unpack zip is the reverse for downloads: if Source is a .zip or a Mercury transport zip (compressed\\*-transport.zip), Mercury copies that one file then unpacks on the destination (the fast local disk). " +
                "That is faster than reading thousands of tiny files from USB or a share. The source zip is kept unless Move is on. Catcher stays send-only (the sender pushes; there is no Catcher pull). " +
                "Skip Compressed (default on) copies video, photos, audio, zip/7z/rar, ISO, and similar as files. " +
                "If the whole job is already compressed, packing is skipped entirely (no zip-of-zips). " +
                "Uncertain pockets sample about 256 MB (100–500 MB class, bounded by pocket size) and skip packing when it would not help. " +
                "Options → Settings holds Never pack and Always consider packing extension lists (add/remove; with or without a leading dot). " +
                "Job options → Extensions… opens that Settings window. Pack list wins over Skip Compressed; never-pack always copies as-is; other extensions keep automated classification. " +
                "Leave Small Files off unless you want to force packing everything eligible.\n\n" +
                "Adaptive copy (default on) times one stream against copying several files at once and against splitting one large file, and keeps a mode only when it is clearly faster. " +
                "The progress header stays on that mode (Testing copy speed, Copying 2 files, Copying 4 files, Copying 2 ranges, or Copying one stream) and names the files in flight. " +
                "A Copy mode readout on the top row shows the same choice in short form (Testing, 2 files, 4 files, 8 files, 2 ranges, One stream, or the number you typed) while the Adaptive checkbox can stay on. The At once checkbox on the mode row uses the number beside it, from 1 to 32, and turns Adaptive off for this copy. Unchecking Adaptive with a number in that box selects At once. The speed probe still does not try that number. The probe log lists each sample on its own lines. " +
                "A short probe burst is not the speed baseline. Mercury drops to one stream only when the sustained rate of the chosen mode later falls off, and the job log records the numbers. " +
                "The winner is remembered for that source volume and destination volume. " +
                "The speed probe runs once when the copy stage starts, or is skipped when that route is already remembered. It does not run again every few files. About every 30 seconds the job log writes a status line — the mode, the files in flight, and the window and job speeds — which is not another probe. " +
                "Packing, hashing, and verify of files already copied run in the gaps: a large file can move in slices while small files zip, unless several files at once was faster. " +
                "A speed cap stays on one stream. Turn Adaptive copy off to force one stream. The tree rundown still follows the copy so the report includes every file.\n\n" +
                "Ignore Storage Limit: still logs Need vs free space but does not abort on thin/growable volumes. " +
                "Stop during that free-space check, and during the file-header scan and pack sample that follow it, cancels the job. " +
                "A header that does not open within 2 seconds is skipped and that scan stops opening files, so one stalled file cannot hold the stage.\n\n" +
                "RoboFlags (button on this tab) opens native copy checkboxes — see the RoboFlags help section. Timestamps default on so dest keeps source creation time.\n\n" +
                "Include source folder name (default on): the selected top-level folder is created at dest. Uncheck for Contents only. Packed zips and unpacked files both follow that landing.\n\n" +
                "Schedule is the calendar start (date and time) plus the days the job may run. All seven days stay on unless you clear some; a cleared day waits until the next selected day, at that scheduled time if one is set, and inside the Window if Window is on. Fix long or duplicate names (default on) suffixes a destination file that would exceed Windows path limits or collide (` - file-transfer`, then ` - file-transfer (2)`) instead of overwriting; turn it off to skip those files. After a job finishes, Names on the queue tile renames destination files and sets their last-write time without copying again."
        },
        new()
        {
            Id = "roboflags",
            Title = "RoboFlags",
            Body =
                "On Transfer → Job options, RoboFlags expands checkboxes for the native .NET copier. Mercury does not run robocopy.exe. " +
                "Flags persist on the job, saved jobs, and the queue. Hover a box for the robocopy cousin.\n\n" +
                "Timestamps — /COPY:T — source creation time + last-write (default on). Windows copy otherwise sets dest CreationTime to now.\n" +
                "Attributes — /COPY:A — read-only, hidden, archive, and similar (default on).\n" +
                "NTFS ACL / security — /COPY:S / /SEC — DACL (default off; fail-soft + log).\n" +
                "Owner — /COPY:O — owner (default off; may need elevation; fail-soft + log).\n" +
                "Directory timestamps — /DCOPY:T — folder creation + last-write (default on).\n" +
                "Empty directories — /E vs /S — create empty source folders (default on).\n" +
                "Unbuffered I/O — /J — Force unbuffered (write-through, sector-aligned). Default off = auto-probe. " +
                "When unchecked, Mercury enumerates types (video, ISO, VHD, …) and, if there is large sequential payload, copies a short buffered sample then an unbuffered sample and keeps the faster mode. " +
                "Small files stay buffered. Probe is skipped if you force unbuffered, if there is no large sequential payload, or if a speed cap (Max MB/s or Throttle Active PC) is already limiting the job. " +
                "Unbuffered tends to help large sequential files on HDD/USB and already-compressed blobs; it hurts thousands of tiny files.\n" +
                "Copy symbolic links as links — /SL — copy links as links (default off: skip reparse, do not follow).\n" +
                "FAT 2s times — /FFT — 2-second compare for skip/verify (default off; turn on for FAT dest).\n" +
                "Exclude hidden/system — /XA:HS — skip hidden and system files/folders (default off).\n" +
                "Purge extra dest files — /PURGE — delete dest extras (default off; extra confirm; destructive).\n\n" +
                "After each file (and after pack-as-zip unpack), Mercury sets File.SetCreationTimeUtc / SetLastWriteTimeUtc and attributes from the source when those boxes are on."
        },
        new()
        {
            Id = "progress",
            Title = "Progress header",
            Body =
                "The pink header is Progress. The Progress title, status chip, Elapsed, and ETA share one top row (Progress and the chip on the left; Elapsed and ETA sit in the top-right). " +
                "Copy mode is a readout on that same top row, between the status chip and Elapsed. The label is Copy mode and the value is the mode actually in use: Testing, 2 files, 4 files, 8 files, 2 ranges, One stream, or the number typed in At once. It changes only when that mode changes, so bytes, speed, ETA, and the file name do not move it. " +
                "Current and Overall bars stay on the next row for running, paused, stopped, and finished (Overall hides only when there is a single job). Each bar shows its name on the left of the bar and its percent in the middle — there is no separate Current / Overall label row. " +
                "Below 1%, the label uses one decimal (0.1%) or <1% so a started job never shows 0%. " +
                "Under those bars, This file (elapsed on this file) and File ETA share one line just above the current-file bar, left-aligned with the Current bar, with left-aligned keys and aligned colons. The current-file bar matches the Current bar’s width (it does not run under Overall); it fills as that file copies, and the landing-relative path (and percent when size is known) sits on the bar without a blur or glow. Between files, while idle, verifying, or writing rundown, that bar is empty, the path is —, and both file clocks are —. Overall job bar and Overall ETA are unchanged. " +
                "The stats table is Stage / File / This stage / Files / Bytes / Speed — inactive cells show — (or last known values), not a different rundown-only layout. Keys are bold; colons and values line up in columns. Elapsed and ETA use the Progress size and the table’s Label / Value fonts. Copy mode (Adaptive, One stream, 2 files, 4 files, 8 files, 2 ranges, and an At once checkbox with a 1 to 32 box) is its own row under that table, lined up with the Speed column. Its left edge is one quarter of the stats width and stays put while bytes, speed, stage time, and file names change. A Copying filename is not repeated as a status line under Types — it is already on the current-file bar. Exception text never replaces the table; errors go to Console and History. " +
                "Overall is copied bytes versus known totals across every queued job. A finished job counts its copied size as both done and total, so job 2 of 2 at <1% cannot show Overall 100%. " +
                "The Global unit checkbox switches Speed between MB/s and Mbps (1 MB/s = 8 Mbps). Its label is the unit you would switch to. " +
                "Job n of m is which queue item (example: 3 of 3). Stage is that job’s pipeline step: enumerate, copy, verify, writing rundown. " +
                "With no running or resumable job the header stays collapsed — no 0/0 files or empty rundown. A part-way last job still shows its last percent and counts so you can Resume last. " +
                "If launch asks to resume an unscheduled stop, the prompt names Source → Dest, the percent, and the time. Choose No to drop that leftover heartbeat so the next launch stays quiet. Yes resumes that named job — not a different catch-up already running. A 0% start that never copied, or a stopped/incomplete job with 0 files, is cleared without asking. " +
                "When two or more jobs are in the queue, the stats table includes Overall files (example: Files: 12/400). " +
                "Job: 2 of 5 is the running job’s place in the listed queue (omitted when there is a single job). " +
                "Stats sit under the bars in a table (key: value), including the current File name. Other status text (Paused, Stopping, Unpacking) still lives in this header — the Transfer tab no longer repeats them. " +
                "Start, Pause, Pause after this file, and Stop sit under the current-file bar at the bottom of this header. Start reads Resume when paused or when Source/Dest match a stopped job you can continue. " +
                "When a job finishes incomplete, Open log on this header (and Job log under View → Console) shows that job’s text log in the Console pane. " +
                "During enumerate, Types shows a mix such as Video: 40 files, 2.1 TB (82%). Each type includes its file count and share of total bytes. If that line would wrap, a one-line summary is shown; more expands the rest as aligned columns (type, files, size, share). " +
                "Writing rundown and Verifying run in the background after copy so the next queued job can start transferring. " +
                "The copier stays one job at a time; Start is enabled when that copy slot is free. Stop during rundown or verify is immediate. " +
                "ETA appears on copy, verify, and rundown once there are enough samples; until then it shows —."
        },
        new()
        {
            Id = "tree",
            Title = "Tree tab",
            Body =
                "Folders only from the current or last job journal — not 125k file nodes. Each row: folder name, Files, Subdirs, Done %, ETA. " +
                "Collapsed Files is the recursive total under that folder. Expanded Files is files sitting in that folder only — child rows show their own counts (recursive if collapsed, direct-only if expanded). " +
                "Subdirs stays the immediate child-folder count. When a parent is expanded and has no files of its own, Done % and ETA show — so they are not copied from the child. " +
                "Expand a folder for the same columns on child folders. Leaf folders show Subdirs as 0. Starts collapsed at the source’s immediate child folders. " +
                "Done % is copied/unpacked/skipped bytes in that subtree versus the enumerated total there (file count if sizes are 0). " +
                "ETA is remaining subtree bytes ÷ job speed, or — until speed exists. Idle with no job is empty."
        },
        new()
        {
            Id = "compare",
            Title = "Compare tab",
            Body =
                "Compare two folders (Source / Destination). Browse or paste including UNC. Compare is a queue job on its own lane: it can run at the same time as a file transfer. Pausing or stopping the transfer does not pause or stop the compare, and pausing or stopping the compare does not pause or stop the transfer. One copy still runs at a time. Compare does not change either folder.\n\n" +
                "Default scan recursively counts folders and files: source/destination totals, source-only (missing on dest, shown in red), dest-only (purple), matching-name folders, and files with the same relative path. It does not hash or compare size/time. " +
                "Advanced also compares size, last-write time (optional FAT 2s, same as RoboFlags), name casing, and files per folder. Tick Hash (xxHash64, the Thorough verify hasher) only if you need content compare — it is off by default because it is slow. " +
                "While hashing, Compare shows a time for the current file, the current folder, and the whole compare (remaining hash bytes ÷ the hash speed). Those times stay — until a speed exists. The File / Folder / Compare bars at the top show elapsed on the left, remaining on the right, and percent in the bar. Counting files has no total yet, so remaining and overall percent stay — and Compare shows counting. The Compare tab lists the real stages (count source, count destination, diff, then hash source / hash destination when hashing) with the current stage, percent when known, elapsed, and remaining. " +
                "A hash compare writes compare-manifest.jsonl in that job's folder: the file list once the count finishes, then each source hash, then each destination hash as it finishes. Closing the app keeps that place and leaves the queue row. Resume or Start continues the remaining hashes when the folders, Advanced, Hash, and FAT settings match. A different folder or a change to those settings starts over. Closing during the initial file count starts the count over. Pause and Cancel keep the manifest. A finished content compare deletes it. " +
                "Hash source for Compare is a checkbox on this tab, off by default. When it is on, Compare writes that file list and the source hashes even if Hash is off, and it can do that while a transfer is running. If Hash is also on, destination hashes still run. A later Compare with Hash on skips source hashes that still match size and last-write time. Pause or Stop keeps the hashes already written.\n\n" +
                "Filters choose which difference kinds appear in the summary, highlight cards, list, and TXT export. Default filters are folder counts and file counts only. " +
                "Highlight cards show the main diffs to act on (top source-only folders in red, dest-only in purple, largest size mismatches, newest time mismatches, hash failures). " +
                "Show destination-only is on by default; turn it off to hide dest-only files and folders from the list and cards. Summary counts and Export TXT still include dest-only. The list below is capped; Export TXT writes the full enabled lists (default name compare-YYYYMMDD-HHMM.txt under Compare reports in Options → Settings, or a path you pick).\n\n" +
                "Add missing to queue creates a catch-up copy Source→Dest or Dest→Source: Include source folder name off (contents of one root into the other), overwrite Skip if dest newer or equal. Source→Dest is the catch-up of items missing on dest. It is added to the Queue and does not start. Enumeration skips files that already match dest — Mercury does not build a custom skip list."
        },
        new()
        {
            Id = "queue",
            Title = "Queue tab",
            Body =
                "This tab is the job list. Add job opens Source, Dest, and options in a window (same Job Options window as a row). Add to queue in that window stores a Pending row and never starts it. " +
                "Select a row and Job Options (or the row’s Job Options) to edit that job. Multi-select is not available — edit one selected job at a time. " +
                "An empty queue shows one line: No jobs in the queue. Each job is a tile: order #, source → dest, status (Pending / Comparing / Transferring / Verifying / Rundown / Paused / On hold / Stopped / Done), flag badges for settings that are on (Compare, Dry Run, Ignore Storage Limit, Unlimited speed, Small Files, Skip Compressed, Window, Schedule, and other non-defaults), and per-tile Start / Resume / Pause / Stop (plus Hold, Job Options, Names when the job has copied files, Remove, Up, Down). A compare row is badged Compare and says Comparing while it runs — it is not a byte copy. Resume on a row starts that stopped, incomplete, paused, or pending job (the chip switches to Preparing) — it is not a dead control; a disabled Resume explains why in its tooltip. " +
                "Job Options pops out speed, Window, retries, overwrite, verify, Dry Run, Small Files, Skip Compressed, Extensions…, Ignore Storage Limit, Schedule (date, time, and days), RoboFlags, Include source folder name (Contents only when wrap is off), Catcher template. Names renames destination files and sets last-write times without copying again. " +
                "Those values are stored on the job you Add — they are not locked to the Transfer tab while a copy runs. " +
                "One copy runs at a time, in listed order: after a job finishes copying, the first not-on-hold Pending transfer that is due starts next " +
                "(a later job will not jump a not-due job ahead of it). A compare does not take that slot and can run beside the copy. Pausing or stopping one does not pause or stop the other. Verifying and writing rundown for a finished copy continue in the background while the next copy starts. " +
                "Queue status says Transferring for the job moving bytes, Verifying or Rundown for post-copy work — not a generic Running. " +
                "Hold marks a queued job On hold so it never auto-starts; it stays until you Unhold or Start/Resume that row. " +
                "Pause all affects every active job. Resume all continues every paused job. Resume last continues the last job’s journal."
        },
        new()
        {
            Id = "console",
            Title = "Console",
            Body =
                "View → Console shows the live log of the current session. Each line starts with the local date and 24-hour time (not UTC, not 12-hour). Search filters lines; Follow stays on the newest line while compare (or any job) logs rapidly — new lines do not uncheck it. Scroll up to pause; scroll back to the end or tick Follow to resume. Errors only hides info. " +
                "Copy copies the view. Job log loads that job’s text log into this pane. Open logs folder opens the logs directory. " +
                "Open log on an incomplete job still lands here. " +
                "A daily error log (mercury-YYYYMMDD.log) is also written under Options → Settings so you can check failures later. " +
                "When a finished job is verifying or writing its rundown off the copy slot, the console logs Verify running in background then Rundown running in background."
        },
        new()
        {
            Id = "history",
            Title = "History",
            Body =
                "View → History lists finished transfers, newest first. Click a row to restore its rundown (started, ended, files, mismatch). Open log on a row that mentions a log (or still has a log file) shows that job’s text log under View → Console. Stored in history.db."
        },
        new()
        {
            Id = "network",
            Title = "Network",
            Body =
                "View → Network creates a Catcher template (public host/IP, public port, internal listen port, optional bind IP). " +
                "Export a .mercury-catch file — the passphrase is not stored in the file. Copy that file to the receiving PC. " +
                "Default public port is 443; Catcher listens on 8443 internally. Mercury does not punch NAT: the router must forward 443 → the Catcher LAN port, and Catcher must already be listening."
        },
        new()
        {
            Id = "catcher",
            Title = "Catcher setup",
            Body =
                "On the receiving PC run MercuryCatcher.exe. Import the .mercury-catch file, enter the same passphrase (required, at least 8 characters), pick a receive folder, Listen, then tick Ready to receive.\n\n" +
                "Status: Offline (no HTTPS), Listening (up but not accepting), Ready (accepting). The sender polls /v1/ready with the template passphrase and pinned TLS fingerprint — never host:port alone.\n\n" +
                "Wrong fingerprint = refuse (possible MITM). Wrong or empty passphrase = unauthorized. " +
                "A different Catcher’s file will not unwrap with this passphrase, and its certificate will not match the pin.\n\n" +
                "v1 sends one zip pack (or a single file). Catcher unpacks the zip into a folder tree and deletes the transport zip. Per-file HTTPS resume is not in this version. TLS cannot be turned off."
        },
        new()
        {
            Id = "theme",
            Title = "Theme",
            Body =
                "Options → Theme opens the theme editor (not a tab). Colours use hex or the picker and apply live. Save / Load / Delete named themes in themes.json. " +
                "Export writes a portable .mercury-theme.json (colours and fonts) you can attach in chat or Import later. " +
                "Fonts are per text type: progress stats, labels/keys, values, body/tabs, buttons, console. " +
                "Hover a colour or font row while the theme editor (or preview) is open to outline the chrome that uses it. " +
                "Closing Theme clears those outlines and closes the preview. " +
                "Hover or click an element in the theme preview to highlight the matching editor rows. Reset restores the shipping default."
        },
        new()
        {
            Id = "settings",
            Title = "Settings",
            Body =
                "Options → Settings (not a tab) lists every path Mercury writes (data folder, error log, job logs, journals, settings.json, last-job.json, queue.json, history.db, themes.json, Catcher files, compare reports). " +
                "Open folder jumps to that location in Explorer. Global bandwidth stays on the Transfer tab.\n\n" +
                "Pack / skip extensions: never-pack copies those types as files; pack list opts types into small-file pockets even if they look compressed. " +
                "Defaults match Skip Compressed (video, photos, audio, archives, ISO). Reset defaults restores that set. Job options → Extensions… opens this window.\n\n" +
                "Default data root is %APPDATA%\\Mercury. Portable (beside the exe) is off unless you tick it (takes effect on next launch) " +
                "or Mercury finds jobs beside the exe and none in AppData — it will keep that journal so Resume last still works."
        }
    ];

    public static IEnumerable<HelpSection> Search(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Sections;
        }

        return Sections.Where(s =>
            s.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            s.Body.Contains(query, StringComparison.OrdinalIgnoreCase));
    }
}

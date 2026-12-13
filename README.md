# RepoDumpKit

![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)
![.NET](https://img.shields.io/badge/.NET-10.0-blue.svg)

RepoDumpKit is a small .NET console tool that creates AI-friendly text dumps of folders. It works with Git repositories in any programming language and with folders outside Git.

It scans the selected folder and writes a structured `.txt` dump of readable text files for code review, debugging, refactoring, and AI-assisted navigation.

## Features

- Generates a single structured text dump for the selected folder.
- Includes a compact directory tree overview.
- Uses Git ignore rules when available and keeps detected tracked `.gitignore` files in the dump.
- Excludes known binary formats and binary-looking files.
- Records skipped files and reasons, with summaries for long lists.
- Adds metadata such as file size, last write time, encoding, SHA-256 hash, and line count.
- Saves up to 10 recent folder paths for repeated runs.
- Lists up to five of the longest included files by line count after a successful dump.
- Writes output files to the current user's Desktop.

## Output format

Each generated dump contains:

- Folder metadata
- AI navigation instructions
- Compact directory tree
- Git-ignored paths, when detected
- Other skipped paths
- Included file manifest
- Numbered file contents

Output files are named like this:

```text
FolderName-yyyyMMddHHmmss.txt
```

Example:

```text
RepoDumpKit-20260508190701.txt
```

## Requirements

- .NET 10 SDK for the build and run commands below
- Windows
- Git (optional, for detecting ignored paths and tracked `.gitignore` files)

Git integration uses Windows `cmd.exe`.

## Build

```bash
dotnet build RepoDumpKit.slnx
```

## Run

Run with an explicit folder path:

```bash
dotnet run --project RepoDumpKit -- "C:\Path\To\Folder"
```

Or run without arguments and enter the folder path when prompted:

```bash
dotnet run --project RepoDumpKit
```

Recent folder paths are stored in:

```text
solution_path_config.txt
```

When the app is run again, it offers to reuse a saved path.

## Publish

```bash
dotnet publish RepoDumpKit/RepoDumpKit.csproj --configuration Release
```

The included publish profile writes to:

```text
RepoDumpKit/bin/Release/net10.0/publish/
```

## How it works

1. Resolves the target folder from the first command-line argument, a saved path, or interactive input.
2. Queries Git for ignored paths and tracked `.gitignore` files when available.
3. Builds a compact tree-style folder overview.
4. Scans readable files while applying Git exclusions and binary filters and skipping symlink or junction directories.
5. Writes a structured dump file to the Desktop.

## Notes

- The contents of `.git/` directories are excluded.
- Text build output and generated files in folders such as `bin/` and `obj/` follow the same Git ignore rules as other text files.
- Binary files are skipped by extension and by sample inspection.
- Line numbers in generated dumps are for navigation only and are not part of the original source files.
- The dump format version is currently `3`.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE).

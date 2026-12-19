# gitdb

A command-line utility that generates the data files in this repository from `vrs-standing-data.sqb`, a
SQLite extract of the aviation data submitted by Virtual Radar Server users to the SDM site.

It runs on Windows and needs .NET Framework 4.8.


## The Extract

A new extract is published every night:

| File | Content |
| ---  | --- |
| https://www.virtualradarserver.co.uk/Files/vrs-standing-data.sqb | The extract as a SQLite database file |
| https://www.virtualradarserver.co.uk/Files/vrs-standing-data.md  | The extract's readme - includes the build date |
| https://www.virtualradarserver.co.uk/Files/vrs-standing-data.zip | All of the above compressed into a ZIP file |


## Building

Either open `src\standing-data.sln` in Visual Studio or use the .NET SDK from the root of the repository:

```
dotnet build src\standing-data.sln -c Release
```

The program is written to `src\gitdb\bin\Release\net48\gitdb.exe`.


## Usage

```
gitdb -update-repo -sqbFile <path> -folder <path> [-creditsDay <day>] [-maxAge <hours>]
```

| Option        | Default | Meaning |
| ---           | ---     | --- |
| `-sqbFile`    |         | The SQLite database file to build the repository from. Mandatory. |
| `-folder`     |         | The root of the repository to update. Mandatory. It must contain `.git`. |
| `-creditsDay` | `Mon`   | The `CREDITS.md` files are only updated on this day of the week. |
| `-maxAge`     | `36`    | The age in hours of the oldest extract to accept. The extract's creation time is read from the `DatabaseVersion` table, not the file date. |

For example:

```
gitdb -update-repo -sqbFile C:\temp\vrs-standing-data.sqb -folder C:\src\standing-data
```

Only files whose content has changed are written. The changes are not committed.

**Files can be deleted.** Anything besides an MD file in the `schema-01` folders of `aircraft`, `airports`,
`model-type` and `routes` that was not generated from the extract is removed.

The registration prefixes are not in the standing data extract so they're never built or changed.


## Exit Codes

| Code | Meaning |
| ---  | --- |
| 0    | The repository is now up to date with the extract. |
| 1    | The command line was not valid or the extract was rejected. No files were changed. |
| 2    | There was an unexpected error. Some files may have been changed so the changes should not be committed. |

An extract is rejected if it is too old, if it is not a version that the program can read or if its version
cannot be read at all.

Progress is written to standard output. Errors are written to standard error.


## Licence

The source is covered by the same licence as the rest of the repository, see `LICENSE` in the root folder.

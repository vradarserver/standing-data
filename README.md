# Standing Data

This repository holds CSV files built from the aviation data submitted by Virtual
Radar Server users to the SDM site. 

## Pull Requests

I do not have any plans to use this repository as a way of getting data into
the SDM database.

Please get in touch before making any pull requests for this repository.

## Corrections

Please submit corrections to aircraft, airlines, airports and routes via the
SDM site: https://sdm.virtualradarserver.co.uk/Edit

Otherwise feel free to email me at the address on the site, or raise an issue
here.

## SQLite Extract

As of 19-Dec-2026 the repository is built using a utility called `gitdb` (source
is in src/gitdb) that gets run from a github action in the early hours of the
morning UK time.

The utility takes the data from an SQLite extract of the database that the live
site builds. If you would prefer to use that rather than the CSV files then it
can be found here:

https://www.virtualradarserver.co.uk/Files/vrs-standing-data.sqb

The MD that describes the SQLite file's schema is here:

https://www.virtualradarserver.co.uk/Files/vrs-standing-data.md

And there's a ZIP that contains both:

https://www.virtualradarserver.co.uk/Files/vrs-standing-data.zip

Couple of points regarding the SQLite extract:

* The main difference between the SQLite extract and the CSV files is that the SQLite
  is not versioned. You can expect there to be breaking changes made to the SQLite's
  schema without any advance warning. That will not happen with the CSV files.

* The SQLite extract's schema is not fully normalised.
# CallOfFile

Call of File is a .NET library for reading and writing Call of Duty's XMODEL_EXPORT/XMODEL_BIN/XANIM_EXPORT/XANIM_BIN files.

Call of File currently is only tested on files from Call of Duty 4 and higher.

Version 8 XModel text exports support the `SBONES` and `SBONE` vertex weight records. These records are specific to the text format.

# Using Call of Duty

Install the package from NuGet:

`dotnet add package CallOfFile`

Releases are versioned by date and build number (`yyyy.M.d.build`).

# Usage

Call of File targets .NET 10.

```csharp
using var reader = TokenReader.Create("model.xmodel_bin");
using var writer = TokenWriter.Create("model.xmodel_export");

writer.WriteTokens(reader.ReadTokens());
```

Tokens can also be read in order:

```csharp
reader.ReadToken<TokenData>("MODEL");
var version = reader.ReadToken<TokenDataUInt>("VERSION").Value;
```

Or written directly:

```csharp
writer.WriteSection("MODEL");
writer.WriteUShort("VERSION", 7);
writer.WriteVector3("OFFSET", Vector3.Zero);
```

# CLI

The `callfile` CLI converts between *_EXPORT and *_BIN files:

```
callfile <paths> [--to bin|export]
```

# Bug Reporting

A lot of work and testing has gone into Call of File, but if you find a bug, feel free to open an issue with as much information as possible including files used and any other information.

# Contributing

Contributions are absolutely welcome, if you'd like to contribute code, then you can fork the repo and make edits, then open a PR, don't worry if you think you're code isn't perfect or well documented, as we can make any edits we feel are necessary to bring it up to scratch!

When contributing, ensure to keep your contributions compatible with the MIT license, this includes any libraries used. Also make sure to keep track of credits for any code you use!

# License/Disclaimers

Call of File is based off research done on files provided in Call of Duty: Black Ops III Mod Tools and research done on export2bin itself to gain interoperability with files stored within the Call of Duty: Black Ops III Mod Tools. It is provided AS IS with no warranty.

Call of File is licensed under the MIT License. See the LICENSE file for more information.

# Credits

* Milosz Krajewski - [LZ4 Compression](https://github.com/MiloszKrajewski/K4os.Compression.LZ4)

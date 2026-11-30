# How to create binary font files

## TrueType fonts

Fonts which ship a `.ttf` / `.otf` file are rendered by the client at runtime and need no generated pages;
`Figtree/` is the first of those. Keep the static weight instances named after the weights the client asks for
(`Light`, `Regular`, `Medium`, `SemiBold`, `Bold`, `Black`) and keep the licence file beside them.

The steps below only apply to fonts which are pre-rendered instead.

## Pre-rendered fonts

There are two options:

## When generating

When using the official BMFont generator, there is a setting in "Export Options" that specifies the output file format. Just set that to "binary" to get the correct file format. Remember to use the file extension ".bin".

## Converting existing fonts

```csharp
using SharpFNT;

string filename = "MyFont.fnt";

var font = BitmapFont.FromFile(filename);

// This value is ignored for Unicode fonts, but serializing will fail
// if this is empty so just set it to ANSI (0 in binary)
if (font.Info.Charset == string.Empty)
{
    font.Info.Charset = "ANSI";
}

font.Save(Path.ChangeExtension(filename, "bin"), FormatHint.Binary);
```
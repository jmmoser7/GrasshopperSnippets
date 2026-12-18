# Grasshopper Snippets for Rhino 9

Insert an example into your Grasshopper canvas, then edit it like any other definition. The Windows download includes **60 project examples and 3 starters**, each with a preview. The examples use Rhino 9, Grasshopper and the included GHA. No extra plugin downloads are needed.

**[Download the plugin and all 63 examples](https://github.com/jmmoser7/GrasshopperSnippets/releases/latest/download/GrasshopperSnippets-Rhino9-Windows.zip)** · [Examples only](https://github.com/jmmoser7/GrasshopperSnippets/releases/latest/download/Snippets.zip) · [GHA only](https://github.com/jmmoser7/GrasshopperSnippets/releases/latest/download/GrasshopperSnipets.gha)

[See the 21 new examples](GALLERY.md) · [Browse all 63 definitions](Snippets/)

**Advanced example** · [Vaulted Shell](Advanced/VaultedShell/) includes embedded geometry, editable panels and fixtures. Its [separate ZIP](https://github.com/jmmoser7/GrasshopperSnippets/releases/download/vaulted-shell-v1.0.0/Vaulted-Shell-Rhino9.zip) includes a helper GHA and requires eight additional plugins.

## Install on Windows

1. In Rhino 9, open Grasshopper. Choose **File → Special Folders → Components Folder**. Keep that folder open and close Rhino.
2. Right-click the downloaded ZIP, open **Properties**, check **Unblock** if shown, and click **OK**. Choose **Extract All**.
3. Copy the extracted **GrasshopperSnippets** folder into the Components Folder. Inside it, keep `GrasshopperSnipets.gha` beside the `Snippets` folder. Move older copies of the GHA out of Grasshopper’s load folders.
4. Reopen Grasshopper. Choose **Snippets → Browse snippets…**, search for **Polygon tower**, click **Insert** and move a slider. You can also open the browser from **Templates → General**.

<p>
  <a href="docs/installed-menu.png"><img src="docs/installed-menu.png" width="49%" alt="Installed Templates toolbar and open Snippets menu above the Polygon tower example"></a>
  <a href="docs/browser.png"><img src="docs/browser.png" width="49%" alt="Browser showing the expanded library with a preview and the Insert button"></a>
</p>

## Connect a separate library

Already using **2.1**? Keep your GHA. To update just the library, extract [Snippets.zip](https://github.com/jmmoser7/GrasshopperSnippets/releases/latest/download/Snippets.zip) to a new folder. This keeps your own files intact. Choose **Snippets → Choose snippets folder…** and select the folder that contains the `.ghx` files. Choose **Use bundled snippets** to return to the library beside the GHA.

Keep each definition and its same-named PNG together. Add your own `.gh` or `.ghx` files, previews and [tags](Snippets/ProjectToolsTags.csv), then reopen the browser. Only insert files you trust. Embedded code can change models or write files.

[Components and requirements](PLUGINS.md) · [Rhino 9 test results](docs/validation.csv) · [Build from source](BUILD.md) · [MIT plugin license](LICENSE) · [Example credits](NOTICE.txt)

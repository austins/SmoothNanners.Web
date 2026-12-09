The [SmoothNanners](https://smoothnanners.com) website. A portal with links to my other websites and content.

Built with ASP.NET Core Razor Pages and statically generated. The website currently has two pages, but may be modified
to support more content in the future; it primarily serves as a template for future projects.

## Tests

Run `dotnet test` to run the TUnit and Playwright end-to-end suite. The suite installs Chromium on first use.
To select one class, run `dotnet test -c Release --treenode-filter "/*/*/IndexTests/*"`.

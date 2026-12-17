# SecretsUI

> [!IMPORTANT]
> **SecretsUI is now part of [DevToolsHub](https://github.com/archteck/DevToolsHub)**, as the *User secrets* tool, and this repository is archived.
> The releases below still work, but new features and fixes only go to DevToolsHub. DevToolsHub reads your SecretsUI settings the first time you open the tool.

Desktop app (Avalonia, .NET 11) to see and edit .NET [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) without hunting for `secrets.json` files or typing `dotnet user-secrets set` over and over.

![Secrets of a project, values hidden](docs/images/secrets.png)

## What it does

- **Finds your projects**: scans a folder of repositories for `.csproj`, `.fsproj` and `.vbproj` files (skipping `bin`, `obj`, `node_modules` and hidden folders) and reads each one's `UserSecretsId`, from the project file or the nearest `Directory.Build.props`. Projects that share an id are flagged, because they read the same secrets.
- **Other secret stores**: lists the folders in the user secrets folder that no scanned project uses, left behind by old or deleted projects, so you can look at them and delete them. Untick *Show stores of projects not in this folder* to see only the scanned folder's projects.
- **Edits secrets**: add, rename, change and remove secrets, then *Save* (Ctrl+S) or *Revert*. Values stay hidden until you choose *Show* on one secret or *Values hidden* for all of them; *Copy* puts a value on the clipboard without showing it. The app asks before it leaves a store with unsaved changes.
- **Enable user secrets**: for a project without a `UserSecretsId`, adds one to the project file, like `dotnet user-secrets init`, keeping the file's formatting.
- **Copy as JSON or environment variables** (*Edit* menu): the secrets nested as they would be in `appsettings.json`, or as `Section__Key=value` lines for Docker or a shell.

![Unsaved changes](docs/images/unsaved.png)

## Where secrets live

The same place .NET reads them from:

- Windows: `%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`
- Linux and macOS: `~/.microsoft/usersecrets/<UserSecretsId>/secrets.json`

The app writes the file the way `dotnet user-secrets` does: one flat JSON object of `"Section:Key": "value"` strings. A file written by hand with nested sections or arrays opens fine (as `Section:Key` and `Items:0`), and is saved flat. Saving goes through a temporary file, refuses to overwrite a file that something else changed since it was opened unless you confirm, and on Linux and macOS creates the file readable by your user only.

User secrets are plain text on disk: they keep secrets out of your repositories, not away from people who can read your home folder. SecretsUI never stores a value anywhere else; its own settings (`settings.json` in the app data folder) hold only the scanned folder and the last store opened.

![Enable user secrets](docs/images/enable.png)

## Install

Download the zip for your OS from [Releases](https://github.com/archteck/SecretsUI/releases), unzip and run `SecretsUI`. The builds are self-contained: no .NET runtime needed. *Help > Check for updates* updates it in place.

## Build

```bash
git clone --recurse-submodules https://github.com/archteck/SecretsUI.git
cd SecretsUI
dotnet test
dotnet run --project src/SecretsUI
```

The updater and GitHub release code come from [AppKit](https://github.com/archteck/AppKit), a git submodule in `external/AppKit`.

## Release

Set `<Version>` in `src/SecretsUI/SecretsUI.csproj`, then push a `v*` tag (e.g. `v1.0.0`). The release workflow builds Windows, Linux and macOS zips and publishes them, even if one OS fails.

## License

MIT, see [LICENSE](LICENSE).

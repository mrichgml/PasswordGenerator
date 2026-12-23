# Building the installer

Password Generator ships as a self-contained Windows x64 setup program built with [Inno Setup](https://jrsoftware.org/isinfo.php) 6 or 7. The installer does not need a code-signing certificate, the .NET Desktop Runtime on the target machine, or any paid packaging tools.

The setup file is named:

```text
PasswordGenerator-Setup-<version>-win-x64.exe
```

Example: `PasswordGenerator-Setup-1.0.0-win-x64.exe`.

## What the installer does

- Installs the published app to `%ProgramFiles%\PasswordGenerator` (you can change the folder during setup).
- Adds a **Password Generator** Start Menu shortcut and an uninstall entry in Windows Settings / Apps & Features.
- Optionally creates a desktop shortcut.
- Bundles the .NET 9 runtime, so a separate runtime install is not required.

The installer is unsigned. Windows SmartScreen may warn on first download; that is expected until a certificate is added later.

## Prerequisites

Build the installer on **Windows 10 or 11** (x64):

| Tool | Why |
| ---- | --- |
| [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) | Restore, build, test, and publish the WPF app |
| [Inno Setup 6 or 7](https://jrsoftware.org/isinfo.php) | Compile `installer/PasswordGenerator.iss` into the setup `.exe` |
| Git (optional) | Used only to pick up a version from a `v*` tag on `HEAD` |

The build script looks for `ISCC.exe` in the usual Inno Setup 6 and 7 folders, including:

```text
C:\Program Files (x86)\Inno Setup 6\ISCC.exe
C:\Program Files\Inno Setup 7\ISCC.exe
%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe
```

GitHub-hosted `windows-latest` runners already include both the .NET SDK and Inno Setup 6.

## One-command local build

From the repository root, in PowerShell:

```powershell
powershell -File .\scripts\build-installer.ps1
```

That command:

1. Restores and builds `PasswordGenerator.slnx` in Release.
2. Runs the MSTest suite (`dotnet test`).
3. Publishes `src/PasswordGenerator.App` as a self-contained `win-x64` folder.
4. Compiles the Inno Setup script.
5. Writes a SHA-256 checksum file.

Pass an explicit version when you need one:

```powershell
powershell -File .\scripts\build-installer.ps1 -Version 1.2.3
```

If you omit `-Version`, the script uses, in order:

1. A `v*` git tag pointing at `HEAD` (`v1.2.3` becomes `1.2.3`).
2. The `<Version>` value in [`Directory.Build.props`](../Directory.Build.props) (currently `1.0.0`).

Skip the test step only when you have already run tests:

```powershell
powershell -File .\scripts\build-installer.ps1 -SkipTests
```

## Where the files land

| Path | Contents |
| ---- | -------- |
| `artifacts/publish/` | Self-contained app files, including `PasswordGenerator.exe` |
| `artifacts/installer/PasswordGenerator-Setup-<version>-win-x64.exe` | Setup program |
| `artifacts/installer/SHA256SUMS.txt` | SHA-256 hash of the setup program |

`artifacts/` is gitignored.

## Manual commands

The script is the supported path. The same steps by hand:

```powershell
dotnet restore PasswordGenerator.slnx
dotnet build PasswordGenerator.slnx -c Release --no-restore
dotnet test PasswordGenerator.slnx -c Release --no-build
dotnet publish src\PasswordGenerator.App\PasswordGenerator.App.csproj `
  -c Release -r win-x64 --self-contained true `
  -o artifacts\publish

& "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe" `
  /DMyAppVersion=1.0.0 `
  /DPublishDir="$pwd\artifacts\publish" `
  /DOutputDir="$pwd\artifacts\installer" `
  installer\PasswordGenerator.iss
```

## Cutting a GitHub release

The **Release** workflow builds, tests, packages, and publishes when you push a version tag:

```powershell
git checkout main
git pull
git tag v1.0.2
git push origin v1.0.2
```

Tag names must start with `v` and a three-part version (`v1.0.2`, `v1.2.3-rc.1`). The workflow:

1. Checks out the tagged commit on `windows-latest`.
2. Builds and runs MSTest.
3. Builds the installer with that version.
4. Creates a GitHub Release for the tag if one does not already exist.
5. Uploads the setup `.exe` and `SHA256SUMS.txt`. If the release already exists, the assets are attached (or replaced) instead of failing.

Creating the release in the GitHub UI before the workflow finishes is fine. The workflow still attaches the installer.

To rebuild and attach assets for an existing tag after a workflow fix, run **Release** from the Actions tab with `workflow_dispatch` and enter that tag (for example `v1.0.1`). That uses the workflow file on the branch you run it from, and checks out the tagged commit to build.

The workflow uses the default `GITHUB_TOKEN` with `contents: write`. No signing secrets are required.

Pull requests and pushes to `main` run the **CI** workflow, which also builds the installer and uploads it as a workflow artifact. That artifact is for inspection; it is not a GitHub Release.

# Student Records deployment and maintenance plan

## Current ClickOnce test publish

- Publish profile: `Properties/PublishProfiles/ClickOnceFolder.pubxml`.
- Output folder: `C:\StudentRecordsClickOnce`.
- Installer launcher: `C:\StudentRecordsClickOnce\setup.exe`.
- Deployment manifest: `C:\StudentRecordsClickOnce\StudentCrud.application`.
- Current ClickOnce version: `1.0.0.1`.
- Configuration: Release, `win-x64`, self-contained; the .NET runtime is included.
- Availability: installed/offline, with a foreground update check before startup.
- Manifest signing: disabled for this local practice publish. The manifest has no publisher identity; do not distribute this unsigned build as a trusted release. Follow the instructor's signing requirements or use an approved certificate before distribution.
- The deployment manifest points to `file:///C:/StudentRecordsClickOnce/StudentCrud.application`. Copying the folder to another computer does not change this deployment/update location. Publish to an approved UNC or web location for multi-computer installation and updates.

## Problems encountered and follow-up

1. Visual Studio's Deploy action failed with an internal `E_UNEXPECTED` error. The application was published using Visual Studio's full-framework MSBuild instead.
2. The .NET SDK's `dotnet msbuild` could compile the app but could not run ClickOnce's `GenerateBootstrapper` task (`MSB4803`). Use the Visual Studio MSBuild executable for ClickOnce publishing.
3. ClickOnce reported that the configured update location was a local path (`MSB3189`). This is acceptable only for local practice; replace it with an instructor-approved network share or web update location for other machines.
4. An earlier self-contained publish resolved a high-severity vulnerable `Microsoft.Bcl.Cryptography` 10.0.15 package. The project now pins 10.0.16; the dependency vulnerability scan reports no vulnerable packages.
5. The ClickOnce output is unsigned because certificate/signing requirements were not provided. Windows may show an unknown publisher warning, and application policy may reject the install. Obtain signing instructions before distribution; a self-signed certificate is practice-only and does not establish publisher identity.
6. A second-computer/new-user installation, login, CRUD, settings persistence, CSV export, error logging, and update installation have not yet been executed. Record actual results here after testing; do not mark these checks passed in advance.
7. The app uses Windows-authenticated SQL Server databases. On another computer/account, confirm network/server availability and grant that Windows identity the least privileges needed for `SchoolDB` login reads and student CRUD. The current student data connection defaults to LocalDB, which is not a shared remote database.

## Release and update procedure

1. Confirm the approved certificate and deployment/update URL. Set the update URL to a stable location accessible to intended users; retain the signing certificate for all future updates.
2. Publish the Release, self-contained `win-x64` profile to the approved location. Increase the ClickOnce revision for each update; command-line publishes do not automatically increment it.
3. Verify `setup.exe`, the `.application` deployment manifest, and the versioned `Application Files` folder are present. Verify the manifest version and deployment/update URL before distribution.
4. Install on a clean Windows user or test machine and record the account, server connectivity, install result, login result, save/export/log results, and settings persistence.
5. Publish a visibly changed build with a higher revision. Launch the installed copy and record whether the configured foreground update check offers/applies the update.
6. Keep installation/update files available at the configured location. Do not remove prior ClickOnce application versions until update behavior is verified and the release is no longer needed.

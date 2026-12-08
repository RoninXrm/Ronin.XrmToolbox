# Web Resource Mapper

Web Resource Mapper is an XrmToolBox plugin for mapping Dataverse web resources to local files and managing download, upload, update, and publish workflows in bulk.

This project was inspired by [**D365 Developer Extensions / D365 Developer Tools**](https://github.com/tsharp/D365DeveloperExtensions) and its web resource workflow in Visual Studio. I wanted something that gave me that same kind of experience while working in **VS Code** instead of being tied to full Visual Studio.

This project was vibe coded using GitHub Copilot. Credit for product ideas and workflow direction belongs to the project owner; implementation execution was handled through Copilot-assisted development.

## What it does

- Loads unmanaged Dataverse solutions
- Loads web resources from the selected solution
- Maps web resources to local files under a chosen root folder
- Downloads selected web resources to disk
- Uploads new web resources from local files and adds them to the selected solution
- Updates selected mapped web resources from local files
- Publishes updated web resources
- Persists mappings and root-folder preferences per connection and solution

## Requirements

- XrmToolBox
- Access to a Dataverse environment
- Permissions to read/update:
  - `solution`
  - `solutioncomponent`
  - `webresource`

## How to use

1. Open **Web Resource Mapper** in XrmToolBox.
2. Connect to your Dataverse environment.
3. Select an unmanaged solution.
4. Click **Load Web Resources**.
5. Choose a root folder.
6. Map files manually or use **Reset + Auto Map**.
7. Run actions as needed:
   - **Download Selected**
   - **Upload New**
   - **Update Selected**

## Screenshots

![Web Resource Mapper Screenshot](ReadmeAssets/WebResourceMapperFullScreenshot.png)

## Notes

- Mappings are stored as relative paths to the selected root folder.
- Prefix-folder handling for publisher prefixes can be remembered per solution.
- Bulk update publishes only the web resources that were updated.

## Project structure

- `WebResourceMapperPlugin.cs` - XrmToolBox plugin entry point
- `UI/` - plugin control and upload dialog
- `Services/` - Dataverse and file operation services
- `Models/` - solution, row, and settings models
- `Logging/` - logging abstraction for control-level logging

## Build

Target framework: **.NET Framework 4.8**

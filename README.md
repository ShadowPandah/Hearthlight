# Hearthlight

## Lux and JK’s Sleeping Giant Inn

**Skyrim Special Edition · AI-generated preview**

The Sleeping Giant Inn can have all the right furniture and still look wrong. A later mod may have replaced the room’s lighting settings. Hearthlight puts the settings from the Lux compatibility patch back on that one interior in Riverwood.

**Skip this if the Lux patch already wins** or you prefer another mod’s lighting. Hearthlight copies the whole cell header, including water and ownership settings where present. If you need a mix of those values, inspect the conflict in SSEEdit first.

### What to install

| Mod | Reference version | Why it matters |
|---|---|---|
| [JK’s Sleeping Giant Inn](https://www.nexusmods.com/skyrimspecialedition/mods/35806) | [1.1.1](https://www.nexusmods.com/skyrimspecialedition/mods/35806?tab=files&file_id=626615) | The interior layout. |
| [Lux](https://www.nexusmods.com/skyrimspecialedition/mods/43158) | [7.0](https://www.nexusmods.com/skyrimspecialedition/mods/43158?tab=files&file_id=649989) | The main lighting mod. |
| [Lux plugin update](https://www.nexusmods.com/skyrimspecialedition/mods/43158) | [7.1](https://www.nexusmods.com/skyrimspecialedition/mods/43158?tab=files&file_id=695761) | Install over the main file for this version. |
| [Lux Patch Hub](https://www.nexusmods.com/skyrimspecialedition/mods/113002) | [7.1](https://www.nexusmods.com/skyrimspecialedition/mods/113002?tab=files&file_id=695703) | Select the JK’s Sleeping Giant Inn option. |

These are the reference versions for Skyrim SE 1.6.1170. Follow each author’s requirements. Check that `Lux - JK's Sleeping Giant inn patch.esp` is enabled alongside JK’s inn and Lux. The patcher checks plugin names and the target cell. It cannot certify other releases.

### Run it in Synthesis

1. Back up your output. Use a separate Skyrim SE profile in [Synthesis](https://github.com/Mutagen-Modding/Synthesis/releases) with the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed.
2. Add this repository as a Git patcher. Choose `InnCompatibility/InnCompatibility.csproj` and use its package versions. If you use a shared group, put Hearthlight after any patcher whose inn header you want to replace.
3. Generate a new output. In SSEEdit, check the winning `CELL` at `Skyrim.esm | 0133C6`. It should match the Lux inn patch. Check the generated plugin’s light flag and masters before deploying.
4. Enter from Riverwood. Check lighting, both sides of the door and furniture use. To undo the change, remove this patcher and restore your previous output.

A new cell override contains no placed objects or navmeshes. If the group already contains this cell, Hearthlight checks that its child records and group metadata stay unchanged. It stops if a required plugin is missing, the cell is deleted or the group has new records outside the light-plugin range.

### For developers

Build with `dotnet build Hearthlight.sln -c Release`. The project pins Mutagen Skyrim 0.53.1 and Synthesis 0.35.5. This preview contains no game assets. A successful build does not verify the lighting in your game.

## Contributors

- [ShadowPandah](https://github.com/ShadowPandah) chose the compatibility goals and maintains this project.
- [OpenAI Codex](https://github.com/codex) contributed the AI-generated implementation, documentation and checks.

The linked mods and upstream tools belong to their respective authors.

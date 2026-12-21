// AI-generated. See README.md for scope and safety checks.
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Synthesis;


// Synthesis supplies a verb. A bare invocation must never auto-detect and patch a game.
if (args.Length == 0 || args[0] is "--help" or "-h")
{
    Console.WriteLine("Hearthlight | AI-generated Skyrim SE patcher");
    Console.WriteLine("Restores the Lux and JK's Sleeping Giant Inn cell header while protecting existing placements and navmeshes.");
    Console.WriteLine("Use Synthesis and review the required input versions and order in README.md.");
    return args.Length == 0 ? 2 : 0;
}

return await SynthesisPipeline.Instance
    .AddPatch<ISkyrimMod, ISkyrimModGetter>(RunPatch)
    .SetTypicalOpen(GameRelease.SkyrimSE, "Hearthlight.esp")
    .Run(args);

static void RunPatch(IPatcherState<ISkyrimMod, ISkyrimModGetter> state)
{
    var key = new FormKey(ModKey.FromNameAndExtension("Skyrim.esm"), 0x133C6);
    var sourceKey = ModKey.FromNameAndExtension("Lux - JK's Sleeping Giant inn patch.esp");
    var enabled = state.LoadOrder.ListedOrder.Where(x => x.Enabled && x.Mod is not null).ToList();
    foreach (string required in new[] { "JK's Sleeping Giant Inn.esp", "Lux.esp", sourceKey.FileName.String })
        if (!enabled.Any(x => x.ModKey == ModKey.FromNameAndExtension(required)))
            throw new InvalidDataException($"Hearthlight needs {required}. Check your Lux Patch Hub options.");
    var contexts = state.LoadOrder.PriorityOrder.Cell().WinningContextOverrides(state.LinkCache);
    var context = contexts.Single(x => x.Record.FormKey == key);
    var source = enabled.First(x => x.ModKey.Equals(sourceKey)).Mod!;
    var sourceCell = source.Cells.SelectMany(x => x.SubBlocks).SelectMany(x => x.Cells).Single(x => x.FormKey == key);
    if (sourceCell.IsDeleted || context.Record.IsDeleted)
        throw new InvalidDataException("The inn cell is marked deleted. Review the conflicting plugins before patching.");
    var existing = state.PatchMod.Cells.SelectMany(x => x.SubBlocks).SelectMany(x => x.Cells).SingleOrDefault(x => x.FormKey == key);
    if (existing?.IsDeleted == true)
        throw new InvalidDataException("Another patcher deleted the inn cell in this group.");
    var before = existing?.DeepCopy();
    var patched = context.GetOrAddAsOverride(state.PatchMod);
    // Forward the intended CELL header. Earlier shared-group children and their
    // group bookkeeping belong to this output and must survive unchanged.
    var headerMask = new Cell.TranslationMask(true)
    {
        Persistent = false,
        Temporary = false,
        NavigationMeshes = false,
        Timestamp = false,
        UnknownGroupData = false,
        PersistentTimestamp = false,
        PersistentUnknownGroupData = false,
        TemporaryTimestamp = false,
        TemporaryUnknownGroupData = false,
    };
    patched.DeepCopyIn(sourceCell, headerMask);
    if (before is null)
    {
        // A newly created header-only override must not import source placements.
        patched.Persistent.Clear();
        patched.Temporary.Clear();
        patched.NavigationMeshes.Clear();
    }
    else
    {
        var childrenMask = new Cell.TranslationMask(false)
        {
            Persistent = true,
            Temporary = true,
            NavigationMeshes = true,
            Timestamp = true,
            UnknownGroupData = true,
            PersistentTimestamp = true,
            PersistentUnknownGroupData = true,
            TemporaryTimestamp = true,
            TemporaryUnknownGroupData = true,
        };
        if (!CellMixIn.Equals(patched, before, childrenMask))
            throw new InvalidOperationException("Existing inn children/group metadata changed.");
    }
    if (!CellMixIn.Equals(patched, sourceCell, headerMask))
        throw new InvalidOperationException("Reviewed Lux/JK CELL header mismatch.");
    MarkLightIfEligible(state.PatchMod);
    Console.WriteLine($"Forwarded CELL {key} settings from {sourceKey}; existing shared CELL={before is not null}; retained {patched.Persistent.Count} persistent/{patched.Temporary.Count} temporary/{patched.NavigationMeshes.Count} navmesh records.");
}

// Never silently convert a shared group with out-of-range records to light.
static void MarkLightIfEligible(ISkyrimMod output)
{
    if (output.EnumerateMajorRecords().Any(r => r.FormKey.ModKey == output.ModKey && r.FormKey.ID > 0xFFF))
        throw new InvalidOperationException("Group contains out-of-range generated forms. Review it before marking ESL.");
    output.IsSmallMaster = true;
}

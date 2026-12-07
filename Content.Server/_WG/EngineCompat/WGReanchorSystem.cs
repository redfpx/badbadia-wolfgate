using Content.Shared._WG.EngineCompat;

namespace Content.Server._WG.EngineCompat;

/// <inheritdoc/>

public sealed class WGReanchorSystem : SharedWGReanchorSystem
{

    public override bool IsReanchoring(EntityUid uid) => false;

}
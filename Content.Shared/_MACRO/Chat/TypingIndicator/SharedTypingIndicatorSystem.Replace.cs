using Robust.Shared.Prototypes;

namespace Content.Shared.Chat.TypingIndicator;

public abstract partial class SharedTypingIndicatorSystem
{
    public void SetIndicatorPrototype(Entity<TypingIndicatorComponent?> ent, ProtoId<TypingIndicatorPrototype> proto)
    {
        if (!Resolve(ent, ref ent.Comp, false))
            return;

        ent.Comp.TypingIndicatorPrototype = proto;
        Dirty(ent, ent.Comp);
    }
}

namespace UniversalLocksPlugin.Plugin;

public partial class UniversalLocks
{
    private void Unload()
    {
        foreach (var entity in BaseNetworkable.serverEntities)
        {
            RestoreEntityLockableState(entity);
        }
    }
}

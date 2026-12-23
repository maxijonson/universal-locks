namespace UniversalLocksPlugin.Plugin;

public partial class UniversalLocks
{
    private void RestoreEntityLockableState(BaseNetworkable entity)
    {
        if (entity is StorageContainer storageContainer && storageContainer.OwnerID != 0)
        {
            var prefab = storageContainer.LookupPrefab<StorageContainer>();
            if (prefab != null)
                storageContainer.isLockable = prefab.isLockable;
        }
        else if (entity is ContainerIOEntity ioContainer && ioContainer.OwnerID != 0)
        {
            var prefab = ioContainer.LookupPrefab<ContainerIOEntity>();
            if (prefab != null)
                ioContainer.isLockable = prefab.isLockable;
        }
    }
}

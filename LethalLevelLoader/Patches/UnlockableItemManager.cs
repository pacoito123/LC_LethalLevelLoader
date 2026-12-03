using System.Collections.Generic;

namespace LethalLevelLoader
{
    public static class UnlockableItemManager
    {
        internal static void PatchVanillaUnlockableItemLists()
        {
            List<UnlockableItem> unlockableItems = (Patches.StartOfRound == null || Patches.StartOfRound.unlockablesList == null) ? null
                : Patches.StartOfRound.unlockablesList.unlockables;
            if (unlockableItems == null || unlockableItems.Count == 0) return;

            for (int i = 0; i < unlockableItems.Count; i++)
            {
                if (!PatchedContent.TryGetExtendedContent(unlockableItems[i], out ExtendedUnlockableItem extendedUnlockableItem))
                {
                    continue;
                }

                extendedUnlockableItem.UnlockableItemID = i;
            }

            if (PatchedContent.CustomExtendedUnlockableItems.Count == 0) return;

            foreach (ExtendedUnlockableItem extendedUnlockableItem in PatchedContent.CustomExtendedUnlockableItems)
            {
                if (extendedUnlockableItem.ContentType is ContentType.External) continue;

                extendedUnlockableItem.UnlockableItemID = unlockableItems.Count;
                unlockableItems.Add(extendedUnlockableItem.UnlockableItem);

                if (extendedUnlockableItem.UnlockableItem.unlockableType != 1) continue;
                if (extendedUnlockableItem.UnlockableItem.prefabObject == null) continue;

                if (extendedUnlockableItem.UnlockableItem.prefabObject.TryGetComponent(out AutoParentToShip autoParentToShip))
                    autoParentToShip.unlockableID = extendedUnlockableItem.UnlockableItemID;

                foreach (PlaceableShipObject placeableShipObject in extendedUnlockableItem.UnlockableItem.prefabObject.GetComponentsInChildren<PlaceableShipObject>(includeInactive: false))
                {
                    placeableShipObject.parentObject = autoParentToShip;
                    placeableShipObject.unlockableID = extendedUnlockableItem.UnlockableItemID;
                }
            }
        }
    }
}
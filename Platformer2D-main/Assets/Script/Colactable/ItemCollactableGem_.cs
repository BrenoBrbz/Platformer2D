using UnityEngine;

public class ItemCollactableGem_: ItemCollactableBase
{
    protected override void OnCollect()
    {
        base.OnCollect();
        ItemManager.Instance.AddGems();
    }
}
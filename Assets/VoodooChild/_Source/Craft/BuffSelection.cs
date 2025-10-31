using UnityEngine;

namespace VoodooChild._Source.Craft
{
    public class BuffSelection : MonoBehaviour
    {
        [SerializeField] private DollView dollView;
        [SerializeField] private Doll doll;
        private void Select(CraftItemProviderBase craftItemProvider)
        {
            switch (craftItemProvider)
            {
                case MaterialProvider materialCraftSo:
                    doll.Add(new CraftMaterial(materialCraftSo.CraftItemSO));
                    break;
                case BuffProvider buffProvider:
                    var example = Instantiate(buffProvider);
                    if (!dollView.TryPlace(example, example.transform))
                    {
                        Destroy(example.gameObject);
                        return;
                    }
                    doll.Add(new CraftBuff(buffProvider.CraftItemSO));
                    example.Place();
                    example.OnInteract += () => Remove(example);
                    break;
            }
        }

        private void Remove(BuffProvider buffProvider)
        {
            Debug.Log(buffProvider.name);
            doll.Remove(buffProvider.CraftItemSO);
            dollView.Remove(buffProvider);
        }

        private void OnEnable()
        {
            CraftItemProviderBase.OnClickEvent += Select;
        }

        private void OnDisable()
        {
            CraftItemProviderBase.OnClickEvent -= Select;
        }
    }
}
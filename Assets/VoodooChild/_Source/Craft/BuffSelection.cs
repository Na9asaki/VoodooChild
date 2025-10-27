using UnityEngine;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
{
    public class BuffSelection : MonoBehaviour
    {
        [SerializeField] private DollView dollView;
        [SerializeField] private Doll doll;
        private void Select(BuffProvider buffProvider)
        {
            switch (buffProvider.BuffCraftSo)
            {
                case MaterialCraftSo materialCraftSo:
                    doll.Add(new CraftMaterial(materialCraftSo));
                    break;
                case BuffCraftSo buffCraftSo:
                    var example = Instantiate(buffProvider);
                    if (!dollView.TryPlace(example, example.transform))
                    {
                        Destroy(example.gameObject);
                        return;
                    }
                    doll.Add(new CraftBuff(buffCraftSo));
                    example.Place();
                    example.OnInteract += () => Remove(example);
                    break;
            }
        }

        private void Remove(BuffProvider buffProvider)
        {
            Debug.Log(buffProvider.name);
            doll.Remove(buffProvider.BuffCraftSo as BuffCraftSo);
            dollView.Remove(buffProvider);
        }

        private void OnEnable()
        {
            BuffProvider.OnClickEvent += Select;
        }

        private void OnDisable()
        {
            BuffProvider.OnClickEvent -= Select;
        }
    }
}
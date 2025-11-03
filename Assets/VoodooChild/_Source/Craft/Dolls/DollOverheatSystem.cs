using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft.Dolls
{
    public class DollOverheatSystem
    {
        private readonly DollCraftModel _dollCraft;
        private float _currentHeatValue;
        private float _minHeatValue;
        private float _maxHeatValue;
        
        public DollOverheatSystem(DollCraftModel dollCraft, float min, float max)
        {
            _dollCraft = dollCraft;
            _minHeatValue = min;
            _maxHeatValue = max;
            _currentHeatValue = min;
        }

        public void Dispose()
        {
        }

        public void Implement()
        {
            // randomize final result (dollModel.Coefficients)
        }

        private void AddHeat(float value)
        {
            _currentHeatValue = Mathf.Clamp(_currentHeatValue + value, _minHeatValue, _maxHeatValue);
        }

        private void ChangeBuffHeat(AbstractCraftItem<BuffAffectScriptableObject> craftItem)
        {
            AddHeat(craftItem.HeatPoints);
        }
        private void ChangeMaterialHeat(AbstractCraftItem<MaterialAffectScriptableObject> craftItem)
        {
            AddHeat(craftItem.HeatPoints);
        }
    }
}
using UnityEngine;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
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

            _dollCraft.OnBuffAdded += AddHeat;
            _dollCraft.OnBuffRemoved += RemoveHeat;
        }

        public void Dispose()
        {
            _dollCraft.OnBuffAdded -= AddHeat;
            _dollCraft.OnBuffRemoved -= RemoveHeat;
        }

        public void Implement()
        {
            // randomize final result (dollModel.Coefficients)
        }

        private void AddHeat(AbstractCraftItem craftItem)
        {
            _currentHeatValue = Mathf.Clamp(_currentHeatValue + craftItem.HeatPoints, _minHeatValue, _maxHeatValue);
        }
        private void RemoveHeat(AbstractCraftItem craftItem)
        {
            _currentHeatValue = Mathf.Clamp(_currentHeatValue - craftItem.HeatPoints, _minHeatValue, _maxHeatValue);
        }
    }
}
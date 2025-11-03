using System;

namespace VoodooChild._Source.Craft.Dolls
{
    public class ReactiveProperty<T>
    {
        public T Value { get; private set; }
        private T _resetedValue { get; set; }
        
        public Action<T> OnValueChanged;

        public ReactiveProperty(T value, T resetedValue)
        {
            Value = value;
            _resetedValue = resetedValue;
        }

        public void Set(T value)
        {
            Value = value;
            OnValueChanged?.Invoke(value);
        }
    }
}
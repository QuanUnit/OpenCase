using Shared.Economy;

namespace Features.Inventory.Data
{
    public readonly struct SkinRevealValue
    {
        public int InputCount { get; }
        public Money Input { get; }
        public Money Result { get; }
        public bool IsLoss => Result < Input;

        public SkinRevealValue(int inputCount, Money input, Money result)
        {
            InputCount = inputCount;
            Input = input;
            Result = result;
        }
    }
}

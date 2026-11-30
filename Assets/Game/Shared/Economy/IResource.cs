using System;

namespace Shared.Economy
{
    public interface IResource<TResource> : IEquatable<TResource>, IComparable<TResource> where TResource : struct, IResource<TResource>
    {
        public bool IsPositive { get; }

        public TResource Add(TResource other);
        public TResource Subtract(TResource other);
    }
}

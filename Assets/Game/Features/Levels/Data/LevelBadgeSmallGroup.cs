using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.Levels.Data
{
    [Serializable]
    public class LevelBadgeSmallGroup
    {
        public IReadOnlyList<LevelBadgePart> Parts => _parts;

        [SerializeField] private List<LevelBadgePart> _parts = new List<LevelBadgePart>();
    }
}

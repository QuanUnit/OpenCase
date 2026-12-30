using System;
using Features.Cases.Data;
using UnityEngine;

namespace Features.Levels.Data
{
    [Serializable]
    public struct LevelReward
    {
        public CaseId CaseId => _caseId;
        public int Openings => _openings;

        [SerializeField] private CaseId _caseId;
        [SerializeField, Min(1)] private int _openings;

        public LevelReward(CaseId caseId, int openings)
        {
            _caseId = caseId;
            _openings = openings;
        }
    }
}

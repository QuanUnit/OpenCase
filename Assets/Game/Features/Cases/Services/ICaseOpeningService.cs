using System.Collections.Generic;
using Features.Cases.Data;
using Features.Skins.Data;
using Shared.Economy;

namespace Features.Cases.Services
{
    public interface ICaseOpeningService
    {
        public Money GetTotalPrice(CaseId caseId, int count);

        public bool CanOpen(CaseId caseId, int count);

        public bool TryOpen(CaseId caseId, int count, out IReadOnlyList<Skin> skins);

        public bool TryOpenFree(CaseId caseId, int count, out IReadOnlyList<Skin> skins);
    }
}

using System.Collections.Generic;
using Features.Skins.Data;

namespace Features.Inventory.Data
{
    public class SelectedSkinsBuffer
    {
        public IEnumerable<Skin> Skins => _skins;

        private HashSet<Skin> _skins = new HashSet<Skin>();
        
        public void AddSelected(Skin skin)
        {
            _skins.Add(skin);
        }

        public void RemoveSelected(Skin skin)
        {
            _skins.Remove(skin);
        }

        public bool Contains(Skin skin)
        {
            return _skins.Contains(skin);
        }

        public bool ContainsAll(IEnumerable<Skin> skins)
        {
            var hasSkins = false;

            foreach (var skin in skins)
            {
                if (_skins.Contains(skin) == false)
                {
                    return false;
                }

                hasSkins = true;
            }

            return hasSkins;
        }

        public void Clear()
        {
            _skins.Clear();
        }
    }
}

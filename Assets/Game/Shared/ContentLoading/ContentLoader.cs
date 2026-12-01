using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;

namespace Shared.ContentLoading
{
    public class ContentLoader : IContentLoader
    {
        private readonly IContentAssetSource _source;
        private readonly Dictionary<ContentKey, ContentLoadEntry> _entries = new Dictionary<ContentKey, ContentLoadEntry>();

        public ContentLoader(IContentAssetSource source)
        {
            _source = source;
        }

        public int TrackedKeysCount => _entries.Count;

        public ContentHandle<T> Acquire<T>(AssetReference reference) where T : Object
        {
            var key = ContentKeys.From(reference);

            if (_entries.TryGetValue(key, out var entry) == false)
            {
                entry = new ContentLoadEntry(key, typeof(T));
                entry.HandlesCount++;
                StartLoad<T>(entry, reference);
            }
            else
            {
                if (entry.AssetType != typeof(T))
                {
                    throw new InvalidOperationException($"Content {key} is loaded as {entry.AssetType.Name}, requested as {typeof(T).Name}");
                }

                entry.HandlesCount++;
            }

            return new ContentHandle<T>(entry, ReleaseHandle);
        }

        private void StartLoad<T>(ContentLoadEntry entry, AssetReference reference) where T : Object
        {
            entry.Operation = _source.Begin<T>(reference);
            _entries.Add(entry.Key, entry);
            entry.Operation.WhenDone(() => Complete(entry));
        }

        private void Complete(ContentLoadEntry entry)
        {
            if (entry.State != ContentLoadState.Loading)
            {
                return;
            }

            if (entry.Operation.IsSucceeded == true)
            {
                entry.State = ContentLoadState.Loaded;
                entry.Asset = entry.Operation.Result;
            }
            else
            {
                entry.State = ContentLoadState.Failed;
                Debug.LogWarning($"Content load failed: {entry.Key}");
            }

            entry.Completion.TrySetResult();

            if (entry.HandlesCount == 0)
            {
                Discard(entry);
            }
        }

        private void ReleaseHandle(ContentLoadEntry entry)
        {
            entry.HandlesCount--;

            if (entry.HandlesCount > 0 || entry.State == ContentLoadState.Loading)
            {
                return;
            }

            Discard(entry);
        }

        private void Discard(ContentLoadEntry entry)
        {
            _entries.Remove(entry.Key);
            _source.Release(entry.Operation);
        }
    }
}

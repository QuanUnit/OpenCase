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
        private readonly ContentLoadingConfig _config;
        private readonly List<IContentSizeEstimator> _sizeEstimators;
        private readonly Dictionary<ContentKey, ContentLoadEntry> _entries = new Dictionary<ContentKey, ContentLoadEntry>();
        private readonly Dictionary<string, ContentGroup> _groups = new Dictionary<string, ContentGroup>();
        private readonly LinkedList<ContentGroup> _cachedGroups = new LinkedList<ContentGroup>();

        public ContentLoader(IContentAssetSource source, ContentLoadingConfig config, List<IContentSizeEstimator> sizeEstimators)
        {
            _source = source;
            _config = config;
            _sizeEstimators = sizeEstimators;
        }

        public int TrackedKeysCount => _entries.Count;

        public long CachedBytes { get; private set; }

        public ContentHandle<T> Acquire<T>(AssetReference reference) where T : Object
        {
            var key = ContentKeys.From(reference);

            if (_entries.TryGetValue(key, out var entry) == false)
            {
                entry = StartLoad<T>(key, reference);
            }
            else
            {
                if (entry.AssetType != typeof(T))
                {
                    throw new InvalidOperationException($"Content {key} is loaded as {entry.AssetType.Name}, requested as {typeof(T).Name}");
                }

                entry.HandlesCount++;
                Activate(entry);
            }

            return new ContentHandle<T>(entry, ReleaseHandle);
        }

        private ContentLoadEntry StartLoad<T>(ContentKey key, AssetReference reference) where T : Object
        {
            var operation = _source.Begin<T>(reference);

            var entry = new ContentLoadEntry(key, typeof(T));
            entry.Operation = operation;
            entry.HandlesCount++;
            Register(entry);

            operation.WhenDone(() => Complete(entry));

            return entry;
        }

        private void Register(ContentLoadEntry entry)
        {
            if (_groups.TryGetValue(entry.Key.AssetGuid, out var group) == false)
            {
                group = new ContentGroup(entry.Key.AssetGuid);
                _groups.Add(group.AssetGuid, group);
            }

            entry.Group = group;
            group.Entries.Add(entry);
            _entries.Add(entry.Key, entry);
            Activate(entry);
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
                Deactivate(entry);
            }
        }

        private void ReleaseHandle(ContentLoadEntry entry)
        {
            entry.HandlesCount--;

            if (entry.HandlesCount > 0 || entry.State == ContentLoadState.Loading)
            {
                return;
            }

            Deactivate(entry);
        }

        private void Activate(ContentLoadEntry entry)
        {
            if (entry.IsActive == true)
            {
                return;
            }

            entry.IsActive = true;

            var group = entry.Group;
            group.ActiveEntriesCount++;

            if (group.CacheNode != null)
            {
                Uncache(group);
            }
        }

        private void Deactivate(ContentLoadEntry entry)
        {
            entry.IsActive = false;

            var group = entry.Group;
            group.ActiveEntriesCount--;

            if (entry.State == ContentLoadState.Failed)
            {
                Discard(entry);
            }

            if (group.ActiveEntriesCount > 0)
            {
                return;
            }

            if (group.Entries.Count == 0)
            {
                _groups.Remove(group.AssetGuid);

                return;
            }

            Cache(group);
            TrimToBudget();
        }

        private void Cache(ContentGroup group)
        {
            group.SizeBytes = EstimateSize(group);
            group.CacheNode = _cachedGroups.AddLast(group);
            CachedBytes += group.SizeBytes;
        }

        private void Uncache(ContentGroup group)
        {
            _cachedGroups.Remove(group.CacheNode);
            group.CacheNode = null;
            CachedBytes -= group.SizeBytes;
        }

        private void TrimToBudget()
        {
            while (CachedBytes > _config.CacheBudgetBytes && _cachedGroups.First != null)
            {
                Evict(_cachedGroups.First.Value);
            }
        }

        private void Evict(ContentGroup group)
        {
            Uncache(group);

            while (group.Entries.Count > 0)
            {
                Discard(group.Entries[group.Entries.Count - 1]);
            }

            _groups.Remove(group.AssetGuid);
        }

        private void Discard(ContentLoadEntry entry)
        {
            entry.Group.Entries.Remove(entry);
            _entries.Remove(entry.Key);
            _source.Release(entry.Operation);
        }

        private long EstimateSize(ContentGroup group)
        {
            var bytesByOwner = new Dictionary<Object, long>();

            foreach (var entry in group.Entries)
            {
                var memory = Estimate(entry.Asset);
                bytesByOwner[memory.Owner] = memory.Bytes;
            }

            var sum = 0L;

            foreach (var bytes in bytesByOwner.Values)
            {
                sum += bytes;
            }

            return sum;
        }

        private ContentMemory Estimate(Object asset)
        {
            foreach (var estimator in _sizeEstimators)
            {
                if (estimator.TryEstimate(asset, out var memory) == true)
                {
                    return memory;
                }
            }

            return new ContentMemory(asset, _config.DefaultAssetSizeBytes);
        }
    }
}

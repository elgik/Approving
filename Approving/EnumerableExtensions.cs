using System.Collections.Immutable;

namespace Approving
{
    public static class EnumerableExtensions
    {
        public static void UpdateBy<TInner, TOuter, TKey>(
            this ICollection<TInner> innerCollection,
            IEnumerable<TOuter> outerCollection,
            Func<TInner, TKey> innerKeySelector,
            Func<TOuter, TKey> outerKeySelector,
            Action<TInner, TOuter> updateAction,
            Func<TOuter, TInner> innerFactory
            )
            where TInner: notnull
        {
            var dictionary = innerCollection
                .Join(outerCollection, innerKeySelector, outerKeySelector, (inner, outer) => (inner, outer))
                .ToDictionary();

            var deletedEntries = innerCollection.Where(s => !dictionary.ContainsKey(s));
            foreach (var deleted in deletedEntries)
            {
                innerCollection.Remove(deleted);
            }

            foreach(var (inner, outer) in dictionary)
            {
                updateAction(inner, outer);
            }

            var newEntries = outerCollection
                .Where(outer => !dictionary.ContainsValue(outer))
                .Select(outer => innerFactory(outer));

            foreach(var newEntry in newEntries)
            {
                innerCollection.Add(newEntry);
            }
        }
    }
}

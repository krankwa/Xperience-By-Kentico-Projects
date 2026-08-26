using System;
using System.Collections.Generic;
using System.Linq;

using CMS.ContentEngine;

namespace HomePro;
public static class ContentItemOrderingExtensions
{

    /// <param name="allFetchedItems">Every published item of the type, already retrieved.</param>
    /// <param name="editorPickedReferences">The widget property's ordered picker references.</param>
    /// <param name="selectContentItemGuid">Reads a single item's <c>ContentItemGUID</c>.</param>
    public static List<TContentItem> InEditorPickedOrder<TContentItem>(
        this IEnumerable<TContentItem> allFetchedItems,
        IEnumerable<ContentItemReference> editorPickedReferences,
        Func<TContentItem, Guid> selectContentItemGuid)
        where TContentItem : class
    {
        var editorPickedGuids = (editorPickedReferences ?? Enumerable.Empty<ContentItemReference>())
            .Select(pickedReference => pickedReference.Identifier);

        return editorPickedGuids
            .Select(pickedGuid => allFetchedItems.FirstOrDefault(
                candidateItem => selectContentItemGuid(candidateItem) == pickedGuid))
            .Where(matchedItem => matchedItem is not null)
            .ToList()!;
    }
}

using System.Collections.Generic;

namespace ResourcesCatalogEngine
{
    public interface ISearchStrategy
    {
        string Name { get; }

        List<Resource> Search(string xmlPath, SearchFilter filter);
    }
}

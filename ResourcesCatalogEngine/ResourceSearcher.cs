using System;
using System.Collections.Generic;

namespace ResourcesCatalogEngine
{
    public class ResourceSearcher
    {
        private ISearchStrategy strategy;

        public ResourceSearcher(ISearchStrategy strategy)
        {
            SetStrategy(strategy);
        }

        public string StrategyName
        {
            get { return strategy.Name; }
        }

        public void SetStrategy(ISearchStrategy newStrategy)
        {
            if (newStrategy == null)
            {
                throw new ArgumentNullException(nameof(newStrategy));
            }
            strategy = newStrategy;
        }

        public List<Resource> Search(string xmlPath, SearchFilter filter)
        {
            return strategy.Search(xmlPath, filter);
        }

        public List<Resource> LoadAll(string xmlPath)
        {
            return strategy.Search(xmlPath, new SearchFilter());
        }
    }
}

using GridOperations;

namespace ProphetAR
{
    public class GridSliceNavigationDestinations : GridSliceNavigation
    {
        public NavigationDestinationSet DestinationSet { get; }
        
        public GridSliceNavigationDestinations(GridSlice slice, NavigationDestinationSet destinationSet) : base(slice)
        {
            DestinationSet = destinationSet;
        }
    }
}
using UnityEngine;

namespace ProphetAR
{
    public abstract class GridSliceNavigation
    {
        public GridSlice Slice { get; }
        
        public GridSliceNavigation(GridSlice gridSlice)
        {
            Slice = gridSlice;
        }
        
        /// <summary>
        /// Transforms global grid coordinates -> normalized grid slice coordinates 
        /// </summary>
        public (int row, int col) NormalizeGridCoords(Vector2Int globalGridCoords)
        {
            (int row, int col) destinationSetCoords = (globalGridCoords - Slice.Origin).ToTuple();
            return destinationSetCoords;
        }

        /// <summary>
        /// Transforms normalized grid slice coordinates -> global grid coordinates
        /// </summary>
        public Vector2Int DenormalizeGridCoords((int row, int col) normalizedGridCoords)
        {
            Vector2Int globalGridCoordinates = Slice.Origin + normalizedGridCoords.ToVector2Int();
            return globalGridCoordinates;
        }
    }
}
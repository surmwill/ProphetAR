using System.Collections.Generic;
using GridOperations;
using UnityEngine;

namespace ProphetAR
{
    public class GameEventCharacterMoveData
    {
        public IEnumerable<Vector2Int> IntermediateStops => _intermediateStops;
        
        public Character Character { get; }
        
        public GridSliceNavigationInstructions NavigationInstructions { get; }

        private readonly List<Vector2Int> _intermediateStops = new();
        
        public void AddStop(Vector2Int gridCoords)
        {
            _intermediateStops.Add(gridCoords);
        }

        public GameEventCharacterMoveData(Character character, GridSliceNavigationInstructions navigationInstructions)
        {
            Character = character;
            NavigationInstructions = navigationInstructions;
        }
    }
}
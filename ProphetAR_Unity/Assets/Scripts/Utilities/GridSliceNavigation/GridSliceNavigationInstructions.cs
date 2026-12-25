using System.Collections.Generic;
using System.Linq;
using GridOperations;
using UnityEngine;

namespace ProphetAR
{
    public class GridSliceNavigationInstructions : GridSliceNavigation
    {
        public NavigationInstructionSet InstructionSet { get; }

        public GridSliceNavigationInstructions(GridSlice gridSlice, NavigationInstructionSet instructionSet) : base(gridSlice)
        {
            InstructionSet = instructionSet;
            InstructionSet.SplitO
        }

        public List<NavigationInstructionSet> SplitOn(IEnumerable<Vector2Int> splitOn)
        {
            InstructionSet = InstructionSet.SplitOnCoordinates(splitOn.Select(NormalizeGridCoords)).ToList();
            
        }
    }
}
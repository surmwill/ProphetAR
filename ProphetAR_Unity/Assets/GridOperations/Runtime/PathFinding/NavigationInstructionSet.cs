using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace GridOperations
{
    public class NavigationInstructionSet : IEnumerable<NavigationInstruction>
    {
        public (int row, int col) Origin { get; }
    
        public (int row, int col) Target { get; }
        
        /// <summary>
        /// Non-null. If no navigation is possible, the entire instruction set will be null.
        /// If we can only navigate to where we currently stand (i.e. Origin == Target), this will be empty and still non-null.
        /// </summary>
        public List<NavigationInstruction> PathToTarget { get; }
        
        public List<(int row, int col)> PathCoordinates { get; } = new();
        
        public int Magnitude { get; }

        private readonly Dictionary<(int row, int col), int> _coordinateToStepNumber = new();

        public NavigationInstructionSet((int row, int col) origin, (int row, int col) target, List<NavigationInstruction> pathToTarget)
        {
            Origin = origin;
            Target = target;
            PathToTarget = pathToTarget;

            (int row, int col) pathCoordinate = origin;
            
            PathCoordinates.Add(pathCoordinate);
            _coordinateToStepNumber.Add(pathCoordinate, 0);
            
            foreach (NavigationInstruction instruction in pathToTarget)
            {
                for (int i = 0; i < instruction.Magnitude; i++, Magnitude++)
                {
                    pathCoordinate = NavigationDirectionUtils.AddInstructionToTuple(pathCoordinate, instruction.Direction);
                    
                    PathCoordinates.Add(pathCoordinate);
                    _coordinateToStepNumber.Add(pathCoordinate, i + 1);
                }
            }

            if (pathCoordinate != target)
            {
                throw new ArgumentException($"Path does not actually end at the target {target}. Ended at {pathCoordinate}");
            }
        }

        public int GetStepNumberForCoordinate((int row, int col) coordinate)
        {
            if (!_coordinateToStepNumber.TryGetValue(coordinate, out int stepNumber))
            {
                Debug.LogWarning($"Coordinate {coordinate} not contained in path");
                return -1;
            }

            return stepNumber;
        }
        
        public bool ContainsCoordinate((int row, int col) coordinate)
        {
            return _coordinateToStepNumber.ContainsKey(coordinate);
        }

        public string ListInstructionsString()
        {
            StringBuilder sb = new StringBuilder();
            
            for (int i = 0; i < PathToTarget.Count; i++)
            {
                NavigationInstruction navigationInstruction = PathToTarget[i];
                sb.AppendLine($"{i}: {navigationInstruction.Direction},{navigationInstruction.Magnitude}");
            }
            
            return sb.ToString();
        }

        public string ListPathCoordinatesString()
        {
            return PathCoordinates.Aggregate(string.Empty, (current, coordinates) 
                => $"({coordinates.row},{coordinates.col})" + (current != string.Empty ? " -> " : string.Empty) + current);
        }   

        public IEnumerator<NavigationInstruction> GetEnumerator()
        {
            return PathToTarget.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
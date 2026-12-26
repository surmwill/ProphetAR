using System;
using System.Collections.Generic;
using System.Linq;
using GridOperations;

namespace ProphetAR
{
    public static class NavigationInstructionSetExtensions
    {
        /// <summary>
        /// Breaks the instruction set up into segments, each segment ending on the splitOn coordinate. The start of each segment begins on the
        /// end of the previous segment. Therefore, the individual segments overlap like hinges and can be joined together.
        /// </summary>
        public static List<NavigationInstructionSet> SplitOnCoordinates(this NavigationInstructionSet instructionSet, IEnumerable<(int row, int col)> splitOn)
        {
            List<(int row, int col)> splitOnFirstToLast = splitOn
                .Where(instructionSet.ContainsCoordinate)
                .OrderBy(instructionSet.GetStepNumberForCoordinate)
                .Distinct()
                .ToList();

            // Always end at the target
            if (!splitOnFirstToLast.Any() || splitOnFirstToLast.Last() != instructionSet.Target)
            {
                splitOnFirstToLast.Add(instructionSet.Target);
            }

            List<NavigationInstructionSet> splitInstructionSets = new List<NavigationInstructionSet>();
            List<NavigationInstruction> currSplitInstructions = new List<NavigationInstruction>();
            
            int pathCoordinateIndex = 0;
            int splitIndex = 0;
            
            (int row, int col) currSplitOrigin = instructionSet.Origin;
            (int row, int col) currSplitOn = splitOnFirstToLast[splitIndex];

            // Handle splitting on the origin. Usually a split involves starting from the end of the previous split and
            // continuing on to the end of the current split. This implies a magnitude >= 1. If we split on the origin, this
            // a special case with magnitude = 0
            if (currSplitOn == instructionSet.Origin)
            {
                splitInstructionSets.Add(new NavigationInstructionSet(instructionSet.Origin, instructionSet.Origin, new List<NavigationInstruction>()));
                splitIndex++;

                if (splitIndex >= splitOnFirstToLast.Count)
                {
                    return splitInstructionSets;
                }
                
                currSplitOrigin = instructionSet.Origin;
                currSplitOn = splitOnFirstToLast[splitIndex];
            }
            
            // Walk through the navigation, checking for a split on each given coordinate
            foreach (NavigationInstruction instruction in instructionSet.PathToTarget)
            {
                NavigationInstruction.NavigationDirection currDirection = instruction.Direction;
                
                int lastDirectionSplitMagnitude = 0;
                int currMagnitude = 1;
                
                for (currMagnitude = 1; currMagnitude <= instruction.Magnitude; currMagnitude++)
                {
                    pathCoordinateIndex++;
                    (int row, int col) pathCoordinates = instructionSet.PathCoordinates[pathCoordinateIndex];
                    
                    // Splitting in the middle of the current direction
                    if (pathCoordinates == currSplitOn)
                    {
                        currSplitInstructions.Add(new NavigationInstruction(currDirection, currMagnitude - lastDirectionSplitMagnitude)); 
                        splitInstructionSets.Add(new NavigationInstructionSet(currSplitOrigin, currSplitOn, currSplitInstructions));

                        // No more splits
                        splitIndex++;
                        if (splitIndex >= splitOnFirstToLast.Count)
                        {
                            return splitInstructionSets;
                        }

                        currSplitOrigin = currSplitOn;
                        currSplitOn = splitOnFirstToLast[splitIndex];
                        
                        lastDirectionSplitMagnitude = currMagnitude;
                        currSplitInstructions = new List<NavigationInstruction>();
                    }
                }
                
                // Add the remaining part of the current direction
                if (instruction.Magnitude - lastDirectionSplitMagnitude > 0)
                {
                    currSplitInstructions.Add(new NavigationInstruction(currDirection, instruction.Magnitude - lastDirectionSplitMagnitude));   
                }
            }

            throw new InvalidOperationException("We should have split on the last coordinate and returned before reaching here");
        }

        /// <summary>
        /// Breaks the instruction set up into segments which only go in a single direction.
        /// Note the end of the previous segment forms the start of the next. Therefore, the segments overlap and can be joined together 
        /// </summary>
        public static List<NavigationInstructionSet> SplitOnDirectionChanges(this NavigationInstructionSet instructionSet, IEnumerable<(int row, int col)> alsoSplitOn = null)
        {
            List<(int row, int col)> lastCoordsBeforeDirectionChange = new List<(int row, int col)>();

            int totalSteps = 0;
            foreach (NavigationInstruction navigationInstruction in instructionSet.PathToTarget)
            {
                totalSteps += navigationInstruction.Magnitude;
                lastCoordsBeforeDirectionChange.Add(instructionSet.PathCoordinates[totalSteps]);
            }

            return SplitOnCoordinates(instructionSet, lastCoordsBeforeDirectionChange.Concat(alsoSplitOn ?? Enumerable.Empty<(int row, int col)>()));
        }
    }
}
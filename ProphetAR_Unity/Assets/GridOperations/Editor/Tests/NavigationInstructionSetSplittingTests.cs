using System.Collections.Generic;
using System.Linq;
using GridOperations;
using NUnit.Framework;
using UnityEngine;

using static GridOperations.NavigationInstruction;

namespace ProphetAR.Tests.NavigationInstructionSetSplitting
{
    public class NavigationInstructionSetSplittingTests
    {
        [Test]
        public void TestIndividualSplitting()
        {
            // (0, 0) -> (1, 0) -> (1, 1) -> (1, 2) -> (2, 2) -> (3, 2)
            List<NavigationInstruction> navigationInstructions = new List<NavigationInstruction>(new[]
            {
                new NavigationInstruction(NavigationDirection.Down, 1),
                new NavigationInstruction(NavigationDirection.Right, 2),
                new NavigationInstruction(NavigationDirection.Down, 2),
            });

            NavigationInstructionSet navigationInstructionSet = new NavigationInstructionSet((0, 0), (3, 2), navigationInstructions);
            List<NavigationInstructionSet> split = navigationInstructionSet.SplitOnCoordinates(new List<(int, int)>
            {
                (0, 0), (1, 0), (1, 1), (1, 2), (2, 2), (3, 2)
            });
            
            // Each point should have its own split. Each split starts at the ending point from the previous split and moves on to its own ending point
            Assert.IsTrue(split.Count == 6);
            
            // For the first split on the origin there is no previous ending point, and we have a special case with a magnitude 0 path
            Debug.Log($"Checking split on origin (coordinate 0)");
            NavigationInstructionSet firstInstructionSet = split[0];
            
            Assert.IsTrue(firstInstructionSet.Origin == (0, 0));
            Assert.IsTrue(firstInstructionSet.PathCoordinates.Count == 1);
            Assert.IsTrue(firstInstructionSet.PathCoordinates[0] == (0, 0));
            Assert.IsTrue(firstInstructionSet.PathToTarget.Count == 0);
            Assert.IsTrue(firstInstructionSet.Magnitude == 0);

            // For the remaining splits they all start from the previous ending point (therefore having magnitude > 0)
            for (int i = 1; i < split.Count; i++)
            {
                (int row, int col) pathCoordinates = navigationInstructionSet.PathCoordinates[i];
                Debug.Log($"Checking split on coordinate {i}: {pathCoordinates}");

                NavigationInstructionSet instructionSet = split[i];
                NavigationInstructionSet prevInstructionSet = split[i - 1];
                
                Assert.IsTrue(instructionSet.Origin == prevInstructionSet.Target);
                Assert.IsTrue(instructionSet.Target == pathCoordinates);
                Assert.IsTrue(instructionSet.PathToTarget.Count == 1, instructionSet.PathToTarget.Count.ToString());
                Assert.IsTrue(instructionSet.PathCoordinates.Count == 2, instructionSet.PathCoordinates.Count.ToString());
                Assert.IsTrue(instructionSet.PathCoordinates[0] == prevInstructionSet.Target);
                Assert.IsTrue(instructionSet.PathCoordinates[1] == pathCoordinates, instructionSet.PathCoordinates[1].ToString() + " " + pathCoordinates);
                Assert.IsTrue(instructionSet.Magnitude == 1);
            }
        }
        
        [Test]
        public void TestSplittingNormalCase()
        {
            // (0, 0) -> (1, 0) -> (1, 1) -> (1, 2) -> (2, 2) -> (3, 2) -> (3, 3) -> (4, 3)
            List<NavigationInstruction> navigationInstructions = new List<NavigationInstruction>(new[]
            {
                new NavigationInstruction(NavigationDirection.Down, 1),
                new NavigationInstruction(NavigationDirection.Right, 2),
                new NavigationInstruction(NavigationDirection.Down, 2),
                new NavigationInstruction(NavigationDirection.Right, 1),
                new NavigationInstruction(NavigationDirection.Down, 1),
            });

            NavigationInstructionSet navigationInstructionSet = new NavigationInstructionSet((0, 0), (4, 3), navigationInstructions);
            
            List<NavigationInstructionSet> split = navigationInstructionSet.SplitOnCoordinates(new List<(int, int)> { (1, 0), (2, 2) });
            Assert.IsTrue(split.Count == 3, split.Count.ToString());

            // Split at (1, 0)
            // First split is (0, 0) -> (1, 0)
            NavigationInstructionSet setOne = split[0];
            
            Assert.IsTrue(setOne.Origin == (0, 0));
            Assert.IsTrue(setOne.Target == (1, 0));
            Assert.IsTrue(setOne.PathCoordinates.Count == 2);
            
            Assert.IsTrue(setOne.PathToTarget.Count == 1, string.Join(", ", setOne.PathToTarget.Select(n => n.Direction)));
            
            Assert.IsTrue(setOne.PathToTarget[0].Direction == NavigationDirection.Down);
            Assert.IsTrue(setOne.PathToTarget[0].Magnitude == 1);
            
            // Split at (2, 2)
            // Second split is (1, 0) -> (1, 1) -> (1, 2) -> (2, 2)
            NavigationInstructionSet setTwo = split[1];
            
            Assert.IsTrue(setTwo.Origin == (1, 0), setTwo.Origin.ToString());
            Assert.IsTrue(setTwo.Target == (2, 2), setTwo.Target.ToString());
            Assert.IsTrue(setTwo.PathCoordinates.Count == 4, setTwo.PathCoordinates.Count.ToString());
            
            Assert.IsTrue(setTwo.PathToTarget.Count == 2, string.Join(", ", setTwo.PathToTarget.Select(n => n.Direction)));
            
            Assert.IsTrue(setTwo.PathToTarget[0].Direction == NavigationDirection.Right);
            Assert.IsTrue(setTwo.PathToTarget[0].Magnitude == 2);
            
            Assert.IsTrue(setTwo.PathToTarget[1].Direction == NavigationDirection.Down);
            Assert.IsTrue(setTwo.PathToTarget[1].Magnitude == 1);
            
            // Leftover split is (2, 2) -> (3, 2) -> (3, 3) -> (4, 3)
            NavigationInstructionSet setThree = split[2];
            
            Assert.IsTrue(setThree.Target == (4, 3), setThree.Target.ToString());
            Assert.IsTrue(setThree.PathCoordinates.Count == 4, setThree.PathCoordinates.Count.ToString());
            
            Assert.IsTrue(setThree.PathToTarget.Count == 3, string.Join(", ", setThree.PathToTarget.Select(n => n.Direction)));
            
            Assert.IsTrue(setThree.PathToTarget[0].Direction == NavigationDirection.Down);
            Assert.IsTrue(setThree.PathToTarget[0].Magnitude == 1);
            
            Assert.IsTrue(setThree.PathToTarget[1].Direction == NavigationDirection.Right);
            Assert.IsTrue(setThree.PathToTarget[1].Magnitude == 1);
            
            Assert.IsTrue(setThree.PathToTarget[2].Direction == NavigationDirection.Down);
            Assert.IsTrue(setThree.PathToTarget[2].Magnitude == 1);
        }
        
        [Test]
        public void TestSplittingOnDirections()
        {
            // (0, 0) -> (1, 0) -> (1, 1) -> (1, 2) -> (2, 2) -> (3, 2)
            List<NavigationInstruction> navigationInstructions = new List<NavigationInstruction>(new[]
            {
                new NavigationInstruction(NavigationDirection.Down, 1),
                new NavigationInstruction(NavigationDirection.Right, 2),
                new NavigationInstruction(NavigationDirection.Down, 2),
            });

            NavigationInstructionSet navigationInstructionSet = new NavigationInstructionSet((0, 0), (3, 2), navigationInstructions);

            List<NavigationInstructionSet> split = navigationInstructionSet.SplitOnDirectionChanges();
            Assert.IsTrue(split.Count == 3);
            
            // Moving right. Split at (1, 0) 
            // (0, 0) -> (1, 0)
            NavigationInstructionSet setOne = split[0];
            Assert.IsTrue(setOne.Origin == (0, 0));
            Assert.IsTrue(setOne.Target == (1, 0));
            
            // Moving down. Split at (1, 2)
            // (1, 0) -> (1, 2)
            NavigationInstructionSet setTwo = split[1];
            Assert.IsTrue(setTwo.Origin == (1, 0));
            Assert.IsTrue(setTwo.Target == (1, 2));
            
            // Moving right. Split at (2, 2)
            // (1, 2) -> (2, 2)
            NavigationInstructionSet setThree = split[2];
            Assert.IsTrue(setThree.Origin == (1, 2));
            Assert.IsTrue(setThree.Target == (3, 2));
        }
        
        [Test]
        public void TestSplitOnEmptyInstructions()
        {
            // No movement, staying at origin
            NavigationInstructionSet navigationInstructionSet = new NavigationInstructionSet((0, 0), (0, 0), new List<NavigationInstruction>());
            
            List<NavigationInstructionSet> split = navigationInstructionSet.SplitOnCoordinates(new List<(int, int)> { (0, 0) });
            Assert.IsTrue(split.Count == 1);
            Assert.IsTrue(split[0].PathCoordinates.Count == 1);
            Assert.IsTrue(split[0].PathCoordinates[0] == (0, 0));
            Assert.IsTrue(split[0].PathToTarget.Count == 0);

            navigationInstructionSet.SplitOnDirectionChanges();
            Assert.IsTrue(split.Count == 1);
            Assert.IsTrue(split[0].PathCoordinates.Count == 1);
            Assert.IsTrue(split[0].PathCoordinates[0] == (0, 0));
            Assert.IsTrue(split[0].PathToTarget.Count == 0);
        }
        
        [Test]
        public void TestEmptySplitOn()
        {
            // (0, 0) -> (1, 0) -> (1, 1) -> (1, 2) -> (2, 2) -> (3, 2)
            List<NavigationInstruction> navigationInstructions = new List<NavigationInstruction>(new[]
            {
                new NavigationInstruction(NavigationDirection.Down, 1),
                new NavigationInstruction(NavigationDirection.Right, 2),
                new NavigationInstruction(NavigationDirection.Down, 2),
            });

            NavigationInstructionSet navigationInstructionSet = new NavigationInstructionSet((0, 0), (3, 2), navigationInstructions);
            List<NavigationInstructionSet> split = navigationInstructionSet.SplitOnCoordinates(new List<(int row, int col)>());
            
            Assert.IsTrue(split.Count == 1);

            NavigationInstructionSet splitNavigationInstructionSet = split.First();
            Assert.IsTrue(navigationInstructionSet.Origin == splitNavigationInstructionSet.Origin);
            Assert.IsTrue(navigationInstructionSet.Target == splitNavigationInstructionSet.Target);
            Assert.IsTrue(navigationInstructionSet.Magnitude == splitNavigationInstructionSet.Magnitude);
        }

        [Test]
        public void TestSkippingOutOfRangeSplit()
        {
            // (0, 0) -> (1, 0)
            NavigationInstruction navigationInstructionDown = new NavigationInstruction(NavigationDirection.Down, 1);
            List<NavigationInstruction> navigationInstructions = new List<NavigationInstruction>(new[] { navigationInstructionDown });
            
            NavigationInstructionSet navigationInstructionSet = new NavigationInstructionSet((0, 0), (1, 0), navigationInstructions);
            List<NavigationInstructionSet> split = navigationInstructionSet.SplitOnCoordinates(new[] { (-1, -1) });

            Assert.IsTrue(split.Count == 1);
            
            NavigationInstructionSet splitNavigationInstructionSet = split.First();
            Assert.IsTrue(navigationInstructionSet.Origin == splitNavigationInstructionSet.Origin);
            Assert.IsTrue(navigationInstructionSet.Target == splitNavigationInstructionSet.Target);
            Assert.IsTrue(navigationInstructionSet.Magnitude == splitNavigationInstructionSet.Magnitude);
        }
    }
}
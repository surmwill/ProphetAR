using System;
using System.Linq;
using GameEvents;
using TMPro;
using UnityEngine;

namespace ProphetAR
{
    public class TestTurnScreenCharacterAbilitiesToolbarUI : MonoBehaviour
    {
        [SerializeField]
        private TestTurnScreenUI _testTurnScreenUI;

        [SerializeField]
        private TMP_Text _currCharacterText = null;
        
        [SerializeField]
        private TMP_Text _abilityPointsText = null;

        [SerializeField]
        private TestTurnScreenCharacterAbilitiesRecyclerUI _characterAbilitiesRecycler = null;

        private Character _currCharacter;

        public void InitLevel()
        {
            BindListeners(true);   
        }

        public void DeInitLevel()
        {
            BindListeners(false);
        }

        private void BindListeners(bool bind)
        {
            foreach (GamePlayer gamePlayer in Level.Current.Players)
            {
                if (bind)
                {
                    gamePlayer.EventProcessor.AddListener<Character>(GameEventNames.GE_OnShowCharacterActionsUI, OnShowCharacterActionsUI);
                    gamePlayer.EventProcessor.AddListener<Character>(GameEventNames.GE_OnCharacterTurnComplete, OnCharacterTurnComplete);
                    gamePlayer.EventProcessor.AddListener<GameEventCharacterStatsModifiedData>(GameEventNames.GE_OnCharacterStatsModified, OnCharacterStatsModified);
                }
                else
                {
                    gamePlayer.EventProcessor.RemoveListener<Character>(GameEventNames.GE_OnShowCharacterActionsUI, OnShowCharacterActionsUI);
                    gamePlayer.EventProcessor.RemoveListener<Character>(GameEventNames.GE_OnCharacterTurnComplete, OnCharacterTurnComplete);
                    gamePlayer.EventProcessor.RemoveListener<GameEventCharacterStatsModifiedData>(GameEventNames.GE_OnCharacterStatsModified, OnCharacterStatsModified);
                }   
            }
        }
        
        // Show the character's abilities
        [GameEventListener(GameEventNames.GE_OnShowCharacterActionsUI)]
        private void OnShowCharacterActionsUI(Character data)
        {
            if (_currCharacter == data)
            {
                return;
            }
            _currCharacter = data;

            _characterAbilitiesRecycler.AppendEntries(data.Abilities.Select(ability => new TestTurnScreenCharacterAbilitiesRecyclerUIData(ability)));
            
            _abilityPointsText.text = $"Action points: {data.Stats.ActionPoints.ToString()}";
            _currCharacterText.text = _currCharacter.name;
        }
        
        // Character turn complete
        [GameEventListener(GameEventNames.GE_OnCharacterTurnComplete)]
        private void OnCharacterTurnComplete(Character data)
        {
            Clear();
        }

        // Show character action points as they decrease
        [GameEventListener(GameEventNames.GE_OnCharacterStatsModified)]
        private void OnCharacterStatsModified(GameEventCharacterStatsModifiedData data)
        {
            if (data.Character == _currCharacter)
            {
                _abilityPointsText.text = $"Action points: {data.CharacterStats.ActionPoints.ToString()}";   
            }
        }

        public void Clear()
        {
            _characterAbilitiesRecycler.Clear();
            _currCharacter = null;
        }
        
    }
}
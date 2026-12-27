using System;
using System.Collections.Generic;
using GameEvents;
using UnityEngine;

namespace ProphetAR
{
    public class TestTurnScreenARObjectSelectionToolbarUI : MonoBehaviour
    {
        [SerializeField]
        private TestTurnScreenUI _testTurnScreenUI = null;
        
        [SerializeField]
        private TestTurnScreenARObjectSelectionRecyclerUI _selectionRecycler = null;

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
            if (bind)
            {
                Level.Current.EventProcessor.AddListener<GE_ShowARObjectSelectionUIOptionsData>(GameEventNames.GE_OnShowARObjectSelectionUI, OnShowARObjectSelectionUI);
                Level.Current.EventProcessor.AddListener(GameEventNames.GE_OnHideARObjectSelectionUI, OnHideARObjectSelectionUI);
            }
            else
            {
                Level.Current.EventProcessor.RemoveListener<GE_ShowARObjectSelectionUIOptionsData>(GameEventNames.GE_OnShowARObjectSelectionUI, OnShowARObjectSelectionUI);
                Level.Current.EventProcessor.RemoveListener(GameEventNames.GE_OnHideARObjectSelectionUI, OnHideARObjectSelectionUI);
            }
        }

        // Selection started
        [GameEventListener(GameEventNames.GE_OnShowARObjectSelectionUI)]
        private void OnShowARObjectSelectionUI(GE_ShowARObjectSelectionUIOptionsData data)
        {
            bool foundCancel = false;

            List<TestTurnScreenARObjectSelectionRecyclerUIData> optionsRecyclerData = new List<TestTurnScreenARObjectSelectionRecyclerUIData>();
            foreach (ARObjectSelectionUIOptionData optionData in data.OptionsData)
            {
                optionsRecyclerData.Add(new TestTurnScreenARObjectSelectionRecyclerUIData(optionData));
                foundCancel = foundCancel || optionData.IsCancelOption;
            }

            if (!foundCancel)
            {
                Debug.LogWarning("No cancel option provided!");
            }
                
            
            _selectionRecycler.AppendEntries(optionsRecyclerData);
        }

        // Selection completed or cancelled
        [GameEventListener(GameEventNames.GE_OnHideARObjectSelectionUI)]
        private void OnHideARObjectSelectionUI()
        {
            Clear();
        }

        public void Clear()
        {
            _selectionRecycler.Clear();
        }
    }
}
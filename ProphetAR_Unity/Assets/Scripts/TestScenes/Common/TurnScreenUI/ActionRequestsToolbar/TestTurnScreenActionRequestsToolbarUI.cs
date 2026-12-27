using System;
using System.Collections.Generic;
using System.Linq;
using GameEvents;
using UnityEngine;

namespace ProphetAR
{
    public class TestTurnScreenActionRequestsToolbarUI : MonoBehaviour
    {
        [SerializeField]
        private TestTurnScreenUI _testTurnScreenUI = null;

        [SerializeField]
        private TestTurnScreenActionRequestsRecyclerUI _actionRequestsRecycler = null;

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
            foreach (GamePlayer player in Level.Current.Players)
            {
                if (bind)
                {
                    player.EventProcessor.AddListener<IEnumerable<GameTurnActionRequest>>(GameEventNames.GE_OnInitialTurnBuilt, OnInitialGameTurnBuilt);
                    player.EventProcessor.AddListener<GE_GameTurnActionsModifiedData>(GameEventNames.GE_GameTurnActionsModified, OnGameTurnActionsModified);
                    
                    player.EventProcessor.AddListener(GameEventNames.GE_OnPostGameTurn, OnPostGameTurn);
                }
                else
                {
                    player.EventProcessor.RemoveListener<IEnumerable<GameTurnActionRequest>>(GameEventNames.GE_OnInitialTurnBuilt, OnInitialGameTurnBuilt);
                    player.EventProcessor.RemoveListener<GE_GameTurnActionsModifiedData>(GameEventNames.GE_GameTurnActionsModified, OnGameTurnActionsModified);
                    
                    player.EventProcessor.RemoveListener(GameEventNames.GE_OnPostGameTurn, OnPostGameTurn);
                }
            }
        }
        
        [GameEventListener(GameEventNames.GE_OnInitialTurnBuilt)]
        private void OnInitialGameTurnBuilt(IEnumerable<GameTurnActionRequest> data)
        {
            _actionRequestsRecycler.AppendEntries(data.Select(actionRequest => new TestTurnScreenActionRequestsRecyclerUIData(actionRequest)));
        }

        [GameEventListener(GameEventNames.GE_OnPostGameTurn)]
        private void OnPostGameTurn()
        {
            Clear();
        }

        public void Clear()
        {
            _actionRequestsRecycler.Clear();
        }

        [GameEventListener(GameEventNames.GE_GameTurnActionsModified)]
        private void OnGameTurnActionsModified(GE_GameTurnActionsModifiedData data)
        {
            if (!data.HasInitialTurnBeenBuilt)
            {
                return;
            }
            
            switch (data.ModificationReason)
            {
                case GE_GameTurnActionsModifiedData.ModificationType.Added:
                    _actionRequestsRecycler.AppendEntries(new[] { new TestTurnScreenActionRequestsRecyclerUIData(data.ModifiedRequest) });
                    break;

                case GE_GameTurnActionsModifiedData.ModificationType.Removed:
                    _actionRequestsRecycler.RemoveAtKey(data.ModifiedRequest.RequestNum);
                    break;

                case GE_GameTurnActionsModifiedData.ModificationType.PriorityChanged:
                {
                    int? firstGreaterPriorityIndex = null;
                    for (int i = 0; i < _actionRequestsRecycler.DataForEntries.Count; i++)
                    {
                        TestTurnScreenActionRequestsRecyclerUIData recyclerData = _actionRequestsRecycler.DataForEntries[i];
                        if (recyclerData.ActionRequest.Priority > data.ModifiedRequest.Priority)
                        {
                            firstGreaterPriorityIndex = i;
                            break;
                        }
                    }

                    if (firstGreaterPriorityIndex.HasValue &&
                        ((firstGreaterPriorityIndex.Value == 0 && _actionRequestsRecycler.DataForEntries[0].ActionRequest != data.ModifiedRequest) ||
                        (_actionRequestsRecycler.DataForEntries[firstGreaterPriorityIndex.Value - 1].ActionRequest != data.ModifiedRequest)))
                    {
                        _actionRequestsRecycler.RemoveAtKey(data.ModifiedRequest.RequestNum);
                        _actionRequestsRecycler.InsertAtIndex(firstGreaterPriorityIndex.Value, new TestTurnScreenActionRequestsRecyclerUIData(data.ModifiedRequest));
                    }
                    else if (!firstGreaterPriorityIndex.HasValue && _actionRequestsRecycler.DataForEntries[^1].ActionRequest != data.ModifiedRequest)
                    {
                        _actionRequestsRecycler.RemoveAtKey(data.ModifiedRequest.RequestNum);
                        _actionRequestsRecycler.AppendEntries(new[] { new TestTurnScreenActionRequestsRecyclerUIData(data.ModifiedRequest) });
                    }

                    break;
                }
            }
        }
    }
}
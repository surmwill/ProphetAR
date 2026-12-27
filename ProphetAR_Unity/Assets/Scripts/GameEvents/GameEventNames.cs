namespace GameEvents
{
    public static class GameEventNames
    {
        #region WITHOUT_DATA

        public const string GE_OnReanchor = "OnReanchor";
        public const string GE_OnPostGameTurn = "OnPostGameTurn";

        public const string GE_OnHideARObjectSelectionUI = "OnHideARObjectSelectionUI";

        #endregion

        #region WITH_DATA
        
        public const string GE_OnInitialTurnBuilt = "OnInitialGameTurnBuilt";
        public const string GE_GameTurnActionsModified = "GameTurnActionsModified";
        
        public const string GE_OnShowARObjectSelectionUI = "OnShowARObjectSelectionUI";
        
        public const string GE_OnShowCharacterActionsUI = "OnShowCharacterActionsUI";
        public const string GE_OnCharacterStatsModified = "OnCharacterStatsModified";
        public const string GE_OnCharacterTurnComplete =  "OnCharacterTurnComplete";

        #endregion
    }
}
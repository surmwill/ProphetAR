namespace GameEvents
{
    public static class GameEventNames
    {
        #region WITHOUT_DATA

        public const string GE_OnReanchor = "OnReanchor";
        public const string GE_OnPostGameTurn = "OnPostGameTurn";

        public const string OnHideARObjectSelectionUI = "OnHideARObjectSelectionUI";

        #endregion

        #region WITH_DATA
        
        public const string GE_OnInitialTurnBuilt = "OnInitialGameTurnBuilt";
        public const string GE_GameTurnActionsModified = "GameTurnActionsModified";
        
        public const string OnShowARObjectSelectionUI = "OnShowARObjectSelectionUI";

        #endregion
    }
}
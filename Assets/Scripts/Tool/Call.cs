public static class Call
{
    private static SetPocdot SetPocdot;
    public static void Set_SetPocdot(SetPocdot setPocdot)
    {
        SetPocdot = setPocdot;
    }
    public static SetPocdot Call_SetPocdot()
    {
        return SetPocdot;
    }

    private static bool GameState;
    public static void SetGameState(bool gameState) {
        GameState = gameState;
    }
    public static bool Call_GameState() {
        return GameState;
    }
}

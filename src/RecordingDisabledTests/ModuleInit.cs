public static class ModuleInit
{
    #region DisableRecording

    [ModuleInitializer]
    public static void Init() =>
        VerifySqlServer.Initialize(recordCommands: false);

    #endregion

    [ModuleInitializer]
    public static void InitOther() =>
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
}

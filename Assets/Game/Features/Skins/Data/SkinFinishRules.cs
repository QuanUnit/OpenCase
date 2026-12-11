namespace Features.Skins.Data
{
    public static class SkinFinishRules
    {
        public static SkinFinish Resolve(bool isStatTrak, bool isSouvenir)
        {
            if (isSouvenir == true)
            {
                return SkinFinish.Souvenir;
            }

            if (isStatTrak == true)
            {
                return SkinFinish.StatTrak;
            }

            return SkinFinish.None;
        }
    }
}

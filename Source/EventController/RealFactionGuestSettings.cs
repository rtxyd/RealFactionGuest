using Verse;

namespace EventController_rQP
{
    public class RealFactionGuestSettings : ModSettings
    {
        /// <summary>
        /// The three settings our mod has.
        /// </summary>
        private int configVersion = 1;
        public static bool strictQuestGuestPower = true;
        public static bool matchesFactionByRace = true;
        public static bool alternativeFaction = true;
        public static float strictChance = 1.0f;
        public static float ideoJoinerWeight = 0.5f;
        public static float normalJoinerWeight = 0.5f;
        public static bool factionLeaderValidator = true;
        public static bool debugOption = false;
        public static bool damageUntilDownedBypassShield = true;
        public static bool dontAdjustXenotypeForRabbie = true;
        public static bool creepJoinerValidator = true;
        public static bool creepJoinerGenerateNoLimit = true;
        /// <summary>
        /// The part that writes our settings to file. Note that saving is by ref.
        /// </summary>
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref configVersion, "configVersion", 0);
            Scribe_Values.Look(ref strictQuestGuestPower, "strictQuestGuest", true);
            Scribe_Values.Look(ref matchesFactionByRace, "matchesFactionByRace", true);
            Scribe_Values.Look(ref factionLeaderValidator, "factionLeaderValidator", true);
            Scribe_Values.Look(ref damageUntilDownedBypassShield, "damageUntilDownedBypassShield", true);
            Scribe_Values.Look(ref creepJoinerValidator, "creepJoinerValidator", true);
            Scribe_Values.Look(ref creepJoinerGenerateNoLimit, "creepJoinerGenerateNoLimit", true);
            if (!creepJoinerValidator)
            {
                creepJoinerGenerateNoLimit = false;
            }
            if (ModsConfig.BiotechActive && ModsConfig.IsActive("RunneLatki.RabbieRaceMod"))
            {
                Scribe_Values.Look(ref dontAdjustXenotypeForRabbie, "dontAdjustXenotypeForRabbie", true);
            }
            else
            {
                Scribe_Values.Look(ref dontAdjustXenotypeForRabbie, "dontAdjustXenotypeForRabbie", false);
            }
            Scribe_Values.Look(ref alternativeFaction, "alternativeFaction", true);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (configVersion < 2)
                {
                    configVersion = 2;
                    alternativeFaction = false;
                }
            }
            Scribe_Values.Look(ref strictChance, "guestChance", 1.0f);
            Scribe_Values.Look(ref normalJoinerWeight, "normalJoinerWeight", 0.5f);
            Scribe_Values.Look(ref ideoJoinerWeight, "ideoJoinerWeight", 0.5f);
        }
        public static void ResetToDefault()
        {
            creepJoinerGenerateNoLimit = true;
            creepJoinerValidator = true;
            strictQuestGuestPower = true;
            damageUntilDownedBypassShield = true;
            if (ModsConfig.BiotechActive && ModsConfig.IsActive("RunneLatki.RabbieRaceMod"))
            {
                dontAdjustXenotypeForRabbie = true;
            }
            factionLeaderValidator = true;
            debugOption = false;
            alternativeFaction = false;
            strictChance = 1f;
            normalJoinerWeight = 0.5f;
            ideoJoinerWeight = 0.5f;
        }
    }
}
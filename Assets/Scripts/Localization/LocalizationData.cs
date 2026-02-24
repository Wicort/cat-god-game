using System.Collections.Generic;
using UnityEngine;

namespace CatGodGame.Localization
{
    [System.Serializable]
    public class LocalizationData
    {
        public PhaseDialogue[] phases;
        public RitualDialogue ritual;
        public SpecialDialogue special;
        
        [System.Serializable]
        public class PhaseDialogue
        {
            public string[] phrases;
        }
        
        [System.Serializable]
        public class RitualDialogue
        {
            public string[] waitComments;
            public string[] teleportPhrases;
            public string ritualStart;
            public string ritualWaitInstruction;
            public string ritualStillnessInstruction;
            public string ritualHoldInstruction;
            public string ritualStillnessFail;
            public string ritualHoldFail;
            public string ritualCompleted;
        }
        
        [System.Serializable]
        public class SpecialDialogue
        {
            public string phase1TeleportHint;
            public string phase3FakeDestroyHint;
            public string phase4Final;
            public string gameRestart;
        }
    }
}

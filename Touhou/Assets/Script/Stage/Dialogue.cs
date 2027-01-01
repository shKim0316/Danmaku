using System;
using System.Collections.Generic;
using UnityEngine;

namespace Danmaku
{
    public enum PortraitState
    {
        Keep,
        Show,
        Hide,
    }

    [Serializable]
    public class PortraitCue
    {
        public PortraitState State;
        public Sprite Sprite;
    }

    [Serializable]
    public class DialogueLine
    {
        public bool IsPlayer;
        public PortraitCue Player;
        public PortraitCue Other;
        [TextArea] public string Text;
        public string Event;
    }

    [CreateAssetMenu(menuName = "Danmaku/Dialogue")]
    public class Dialogue : ScriptableObject
    {
        public List<DialogueLine> Lines;
    }
}
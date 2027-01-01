using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    public class Mob : Enemy
    {
        [SerializeField] SpellCard spell;
        [SerializeField] List<SpellCard> spells;

        public int spellIndex = 0;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            spellIndex = 0;
            if(spells.Count <= 0) return;
            spell = spells[spellIndex];
            Play(spells[spellIndex]);
        }
    }
}

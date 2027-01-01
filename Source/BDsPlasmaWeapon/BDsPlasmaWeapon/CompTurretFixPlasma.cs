using System.Collections.Generic;
using BillDoorsFramework;
using CombatExtended;
using Verse;

namespace BDsPlasmaWeapon
{
    public class CompTurretFixPlasma : CompTurretFix
    {
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (TurretGun == null)
            {
                yield break;
            }
            foreach (ThingComp comp in TurretGun.AllComps)
            {
                if (comp is CompAmmoUser)
                {
                    continue;
                }
                foreach (Gizmo gizmo in comp.CompGetGizmosExtra())
                {
                    yield return gizmo;
                }
            }
        }
    }
}

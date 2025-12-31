using AIRobot;
using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace MiscRobotsWorkTabSupport
{
    [HarmonyPatch]
    static class MainTabWindow_PawnTable_Patches
    {
        public static IEnumerable<Pawn> Postfix(IEnumerable<Pawn> values)
        {
            foreach (var x in values) yield return x;

            foreach (X2_Building_AIRobotRechargeStation item in Find.CurrentMap.listerBuildings.AllBuildingsColonistOfClass<X2_Building_AIRobotRechargeStation>())
            {
                if (item?.Spawned == true && !item.Destroyed && item.GetRobot != null)
                {
                    yield return item.GetRobot;
                }
            }
        }

        static MethodBase TargetMethod()
        {
            Type workTab = typeof(MainTabWindow_Work);
            try
            {
                ((Action)(() => workTab = typeof(WorkTab.MainTabWindow_WorkTab)))();
            }
            catch (TypeLoadException) { }
            catch (Exception) { }

            PropertyInfo pawns = workTab.GetProperty("Pawns", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.GetProperty);

            return pawns.GetGetMethod(true);
        }
    }
}

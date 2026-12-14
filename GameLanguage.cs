using System;

// The only file that touches game types. A renamed game class breaks the build here and nowhere else.
#if DUMPCHECK
using Assets.Scripts.PeroTools.Commons;
using Assets.Scripts.PeroTools.Nice.Datas;
using Assets.Scripts.PeroTools.Nice.Interface;
using GameAccount = Account.GameAccountSystem;
#else
using Il2CppAssets.Scripts.PeroTools.Commons;
using Il2CppAssets.Scripts.PeroTools.Nice.Datas;
using Il2CppAssets.Scripts.PeroTools.Nice.Interface;
using GameAccount = Il2CppAccount.GameAccountSystem;
#endif
using UnityEngine;

namespace LocalizeLib
{
    internal static class GameLanguage
    {
        /// <summary>The game's own language id (English, Japanese, ...), or null while the game is not ready.</summary>
        internal static string ReadName()
        {
            try
            {
                return VariableUtils.GetResult<string>(Singleton<DataManager>.instance["Account"]["Language"]);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>The same setting as Unity's enum, or null while the game is not ready.</summary>
        internal static SystemLanguage? ReadSystem()
        {
            try
            {
                return GameAccount.instance.GetLanguage();
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}

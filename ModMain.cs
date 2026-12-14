using MelonLoader;

namespace LocalizeLib
{
    /// <summary>
    /// The melon only exists to watch the game's language setting once per frame, so that
    /// <see cref="Utils.LanguageChanged"/> fires. Reading strings does not depend on it.
    /// </summary>
    public class ModMain : MelonMod
    {
        public override void OnUpdate()
        {
            Utils.Poll();
        }
    }
}

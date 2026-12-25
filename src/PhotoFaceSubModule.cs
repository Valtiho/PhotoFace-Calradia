using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace PhotoFace.Calradia
{
    /// <summary>
    /// Entry point for the PhotoFace - Calradia module.
    /// This initial Core only confirms that the module was loaded.
    /// </summary>
    public sealed class PhotoFaceSubModule : MBSubModuleBase
    {
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            InformationManager.DisplayMessage(
                new InformationMessage("[PhotoFace] Core 0.1.0 carregado."));
        }
    }
}

using MetalPots.Blocks;
using MetalPots.src;
using MetalPots.src.Block;
using MetalPots.src.System.cooking;
using Vintagestory.API.Common;

namespace MetalPots
{
    public class MetalPotsModSystem : ModSystem
    {
        MetalPotsConfig config = new MetalPotsConfig();

        public override void StartPre(ICoreAPI api)
        {
            LoadConfig(api);
            ApplyConfig(api);
        }
        public override void Start(ICoreAPI api)
        {
            api.RegisterBlockClass( "MPBlockCookingContainer", typeof(MPBlockCookingContainer));
            api.RegisterBlockClass("MPBlockCookedContainer", typeof(MPBlockCookedContainer));
            api.RegisterBlockClass("MPBlockCrock", typeof(MPBlockCrock));
        }

        public void LoadConfig(ICoreAPI api)
        {
            MetalPotsConfig configondisk = api.LoadModConfig<MetalPotsConfig>("metalpotconfig");
            if (configondisk != null && configondisk.version == config.version)
            {
                config = configondisk;
            }
            else
            {
                config = new MetalPotsConfig();
                api.StoreModConfig(config, "metalpotconfig");
                string reason = configondisk == null ? "[Metal Pots] No config found, creating new one." : "[Metal Pots] Config version mismatch, creating new one.";
                api.Logger.Warning(reason);
            }
        }

        public void ApplyConfig(ICoreAPI api) { 
            api.World.Config.SetBool("enableMetalCans", config.EnableMetalCans);
            api.World.Config.SetBool("enableMetalPots", config.EnableMetalPots);
        }
    }
}
